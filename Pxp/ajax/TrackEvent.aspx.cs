using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// Receives batched UI events from EventTracker.js and writes one JSON line per event
/// via log4net (PaymentXP.BusinessObjects.UIEventLog logger).
///
/// Single-method handler. Defensive at every step:
///   - feature flag off  -> {"ok":true,"disabled":true}
///   - non-POST          -> 405
///   - empty/malformed   -> {"ok":true} (silent drop)
///   - any exception     -> logged to PaymentXPErrorLog, response still {"ok":true}
///   - TES-141 Fady Massoud/Mike Hojati
/// </summary>
public partial class ajax_TrackEvent : System.Web.UI.Page
{
    private static readonly log4net.ILog Log =
        log4net.LogManager.GetLogger("PaymentXP.BusinessObjects.UIEventLog");

    protected void Page_Load(object sender, EventArgs e)
    {
        Response.ContentType = "application/json";
        try
        {
            // FAIL-SAFE: missing/empty/non-"true" flag => silent no-op
            if (!EventTrackerInjectorModule.Cfg.IsTrue("UIEventTracking.Enabled"))
            {
                Response.Write("{\"ok\":true,\"disabled\":true}");
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return;
            }

            if (Request.HttpMethod != "POST")
            {
                Response.StatusCode = 405;
                Response.Write("{\"ok\":false}");
                HttpContext.Current.ApplicationInstance.CompleteRequest();
                return;
            }

            // Read body defensively - null/empty body => no-op success
            string body = null;
            try
            {
                using (var sr = new System.IO.StreamReader(Request.InputStream))
                    body = sr.ReadToEnd();
            }
            catch { }

            if (string.IsNullOrWhiteSpace(body))
            {
                Response.Write("{\"ok\":true}"); HttpContext.Current.ApplicationInstance.CompleteRequest(); return;
            }

            var js = new System.Web.Script.Serialization.JavaScriptSerializer();
            Dictionary<string, object> payload = null;
            try { payload = js.Deserialize<Dictionary<string, object>>(body); } catch { }
            if (payload == null)
            {
                Response.Write("{\"ok\":true}"); HttpContext.Current.ApplicationInstance.CompleteRequest(); return;
            }

            System.Collections.ArrayList events = null;
            if (payload.ContainsKey("events"))
                events = payload["events"] as System.Collections.ArrayList;
            if (events == null || events.Count == 0)
            {
                Response.Write("{\"ok\":true}"); HttpContext.Current.ApplicationInstance.CompleteRequest(); return;
            }

            // Session reads - every one defensive, every one nullable
            string username = null; string userId = null; string merchantId = null; string deviceId = null;
            try { var u = UserSessions.CurrentUser; if (u != null) { username = u.UserName; userId = u.UserID; } } catch { }
            try { var m = UserSessions.CurrentMerchant; if (m != null) merchantId = m.ID; } catch { }
            try { deviceId = UserSessions.DeviceId; } catch { }

            string appName = null;
            if (payload.ContainsKey("appName") && payload["appName"] != null)
                appName = Convert.ToString(payload["appName"]);
            if (string.IsNullOrWhiteSpace(appName)) appName = "unknown";

            var serverTs = DateTime.UtcNow.ToString("o");
            var ip = Request.UserHostAddress;
            var ua = Request.UserAgent;

            int max = Math.Min(events.Count, 100);
            for (int i = 0; i < max; i++)
            {
                var ev = events[i] as Dictionary<string, object>;
                if (ev == null) continue; // skip malformed entries

                ev["appName"] = appName;
                ev["serverTs"] = serverTs;
                ev["username"] = username;
                ev["userId"] = userId;
                ev["merchantId"] = merchantId;
                ev["deviceId"] = deviceId;
                ev["ip"] = ip;
                ev["userAgent"] = ua;

                try { Log.Info(js.Serialize(ev)); } catch { } // never let log4net failure abort the batch
            }

            Response.Write("{\"ok\":true}");
        }
        catch (Exception ex)
        {
            try
            {
                PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog
                    .InfoFormat("TrackEvent error: {0}", ex);
            }
            catch { }
            try { Response.Write("{\"ok\":true}"); } catch { }
        }
        finally
        {
            try { HttpContext.Current.ApplicationInstance.CompleteRequest(); } catch { }
        }
    }
}
