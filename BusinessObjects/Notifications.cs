using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace PaymentXP.BusinessObjects
{

    public enum NotificationStatus : int
    {
        New = 1,
        Processed = 2,
        Ignored = 3,
        Error = 4
    }

    public class Notifications
    {

        private int _ID;

        public int ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        private string _UID;

        public string UID
        {
            get { return _UID; }
            set { _UID = value; }
        }

        private string _AppName;

        public string AppName
        {
            get { return _AppName; }
            set { _AppName = value; }
        }

        private string _IPAddress;

        public string IPAddress
        {
            get { return _IPAddress; }
            set { _IPAddress = value; }
        }

        private DateTime _DateCreated;

        public DateTime DateCreated
        {
            get { return _DateCreated; }
            set { _DateCreated = value; }
        }

        private string _PostValues;

        public string PostValues
        {
            get { return _PostValues; }
            set { _PostValues = value; }
        }

        private string _GetValues;

        public string GetValues
        {
            get { return _GetValues; }
            set { _GetValues = value; }
        }

        private int _StatusID;

        public int StatusID
        {
            get { return _StatusID; }
            set { _StatusID = value; }
        }

        private DateTime _DateUpdated;

        public DateTime DateUpdated
        {
            get { return _DateUpdated; }
            set { _DateUpdated = value; }
        }

        public Dictionary<string, string> DiPost = null;

        public Dictionary<string, string> DiGet = null;

        public Notifications(HttpRequest request)
        {
            string clientIp = CommonUtility.WebUtil.GetTrueClientIP(request);

            this.ID = 0;
            this.UID = "";
            this.AppName = CommonUtility.Util.if_s(request.QueryString["AppName"]);
            this.IPAddress = clientIp;
            this.PostValues = request.Form.ToString();
            this.GetValues = request.QueryString.ToString();

            this.DiPost = CommonUtility.Util.UrlToDict(request.Form.ToString()); 
            this.DiGet = CommonUtility.Util.UrlToDict(request.QueryString.ToString());
        }

        public Notifications()
        {
            this.ID = 0;
            this.UID = "";
            this.AppName = "";
            this.IPAddress = "";
            this.PostValues = "";
            this.GetValues = "";
        }
    }
}
