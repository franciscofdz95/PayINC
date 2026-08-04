using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

/// <summary>
/// HTTP module that auto-injects the EventTracker config + script tag into every HTML response
/// right before </body>. Read-only, additive, fail-safe.
///
/// Controlled by Web.config appSettings:
///   UIEventTracking.Enabled   ("true" to enable; anything else = off)
///   UIEventTracking.AppName   (portal identifier, e.g. "PXP")
///   UIEventTracking.Endpoint  (~/ajax/TrackEvent.aspx)
///   UIEventTracking.ScriptUrl (~/js/EventTracker.js)
///
/// On any failure the original response is passed through unchanged and a single line is
/// written to the existing PaymentXPErrorLog. The host page is never affected.
/// TES-141 Fady Massoud/Mike Hojati
/// </summary>
public sealed class EventTrackerInjectorModule : IHttpModule
{
    public void Init(HttpApplication app)
    {
        app.PostReleaseRequestState += OnPostReleaseRequestState;
    }

    public void Dispose() { }

    private static void OnPostReleaseRequestState(object sender, EventArgs e)
    {
        try
        {
            var app = (HttpApplication)sender;
            var req = app.Request;
            var resp = app.Response;

            // FAIL-SAFE: missing/empty/non-"true" flag => treat as OFF
            var enabled = Cfg.IsTrue("UIEventTracking.Enabled");
            if (!enabled) return;

            //apply screen filtering
            var enabledScreens = Cfg.Get("UIEventTracking.Screens", "").Trim();
            if (!string.IsNullOrWhiteSpace(enabledScreens))
            {
                var enabledScreensList = enabledScreens
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .Distinct()
                    .ToList();

                string currentPage = Path.GetFileName(app.Request.Url.AbsolutePath) ?? string.Empty;
                bool isMatch = enabledScreensList.Any(screen =>
                    string.Equals(currentPage, screen, StringComparison.OrdinalIgnoreCase));
                if (!isMatch) return;
            }

            // Only modify HTML responses
            var ct = resp.ContentType ?? "";
            if (ct.IndexOf("text/html", StringComparison.OrdinalIgnoreCase) < 0) return;

            // Don't touch redirects, downloads, or non-2xx responses
            if (resp.StatusCode < 200 || resp.StatusCode >= 300) return;
            if (resp.HeadersWritten) return;

            // All config values are read defensively - null/empty falls back to a safe default.
            var endpoint = ResolveVirtual(Cfg.Get("UIEventTracking.Endpoint", "~/ajax/TrackEvent.aspx"));
            var scriptUrl = ResolveVirtual(Cfg.Get("UIEventTracking.ScriptUrl", "~/js/EventTracker.js"));
            var appName = Cfg.Get("UIEventTracking.AppName", "unknown");

            // If any fallback ended up empty (shouldn't happen, but defensive), skip injection entirely.
            if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(scriptUrl)) return;

            var transactionId = GetTransId(req);
            var transactionType = GetTransactionType(req);
            var transTypeId = GetTransTypeId(req);

            var inject =
                "<script type=\"text/javascript\">window.EventTrackerConfig={" +
                "enabled:" + (enabled ? "true" : "false") + "," +
                "endpoint:\"" + HttpUtility.JavaScriptStringEncode(endpoint) + "\"," +
                "appName:\"" + HttpUtility.JavaScriptStringEncode(appName) + "\"," +
                "transactionId:\"" + HttpUtility.JavaScriptStringEncode(transactionId) + "\"," +
                "transactionType:\"" + HttpUtility.JavaScriptStringEncode(transactionType) + "\"," +
                "transTypeId:\"" + HttpUtility.JavaScriptStringEncode(transTypeId) + "\"};</script>" +
                "<script type=\"text/javascript\" async src=\"" +
                HttpUtility.HtmlAttributeEncode(scriptUrl) + "\"></script>";

            resp.Filter = new InjectBeforeBodyEndFilter(resp.Filter, resp.ContentEncoding, inject);
        }
        catch (Exception ex)
        {
            // FAIL-SAFE: never break the response
            try
            {
                PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog
                    .InfoFormat("EventTrackerInjector init error: {0}", ex);
            }
            catch { }
            // do nothing - original response stream remains in place
        }
    }

    // Defensive config helpers - used by both the module and the endpoint.
    internal static class Cfg
    {
        public static bool IsTrue(string key)
        {
            var v = ConfigurationManager.AppSettings[key];
            return !string.IsNullOrWhiteSpace(v)
                && string.Equals(v.Trim(), "true", StringComparison.OrdinalIgnoreCase);
        }

        public static string Get(string key, string fallback)
        {
            var v = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(v) ? fallback : v.Trim();
        }
    }

    // Tolerates absolute URLs (http/https), app-relative paths (~/...), and bare paths.
    // Returns null for null/empty/whitespace input.
    private static string ResolveVirtual(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        try
        {
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return path;
            return VirtualPathUtility.ToAbsolute(path);
        }
        catch { return path; }
    }

    private static string GetTransId(HttpRequest req)
    {
        try { return (req.QueryString["TransID"] ?? string.Empty).Trim(); }
        catch { return string.Empty; }
    }

    private static string GetTransactionType(HttpRequest req)
    {
        try { return (req.QueryString["Type"] ?? string.Empty).Trim(); }
        catch { return string.Empty; }
    }

    private static string GetTransTypeId(HttpRequest req)
    {
        try { return (req.QueryString["TransTypeID"] ?? string.Empty).Trim(); }
        catch { return string.Empty; }
    }

    /// <summary>
    /// Response filter that scans outbound HTML for </body> and injects the script block
    /// immediately before it. If anything goes wrong, forwards original bytes unchanged.
    /// </summary>
    private sealed class InjectBeforeBodyEndFilter : Stream
    {
        private readonly Stream _inner;
        private readonly Encoding _enc;
        private readonly byte[] _injection;
        private bool _injected;
        private bool _failed;

        public InjectBeforeBodyEndFilter(Stream inner, Encoding enc, string injection)
        {
            _inner = inner;
            _enc = enc ?? Encoding.UTF8;
            _injection = _enc.GetBytes(injection);
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            if (_failed || _injected) { _inner.Write(buffer, offset, count); return; }
            try
            {
                var chunk = _enc.GetString(buffer, offset, count);
                int idx = chunk.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
                if (idx < 0) { _inner.Write(buffer, offset, count); return; }
                var pre = _enc.GetBytes(chunk.Substring(0, idx));
                var post = _enc.GetBytes(chunk.Substring(idx));
                _inner.Write(pre, 0, pre.Length);
                _inner.Write(_injection, 0, _injection.Length);
                _inner.Write(post, 0, post.Length);
                _injected = true;
            }
            catch (Exception ex)
            {
                _failed = true;
                try
                {
                    PaymentXP.BusinessObjects.Logging.XPLogger.PaymentXPErrorLog
                        .InfoFormat("EventTrackerInjector filter error (passthrough): {0}", ex);
                }
                catch { }
                _inner.Write(buffer, offset, count);
            }
        }

        public override void Flush() { _inner.Flush(); }
        public override bool CanRead { get { return false; } }
        public override bool CanSeek { get { return false; } }
        public override bool CanWrite { get { return true; } }
        public override long Length { get { return _inner.Length; } }
        public override long Position
        {
            get { return _inner.Position; }
            set { _inner.Position = value; }
        }
        public override int Read(byte[] b, int o, int c) { throw new NotSupportedException(); }
        public override long Seek(long o, SeekOrigin r) { throw new NotSupportedException(); }
        public override void SetLength(long v) { throw new NotSupportedException(); }
    }
}
