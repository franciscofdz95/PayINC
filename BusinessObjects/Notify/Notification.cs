using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace PaymentXP.BusinessObjects.Notify
{
    public abstract class Notification : INotification
    {
        protected const string PARAM_REGX_PATTERN = @"\[\[[A-Za-z0-9_]*\]\]";
        protected string _Name = string.Empty;
        protected List<INotificationMessage> _Messages = new List<INotificationMessage>();
        protected string _Header = string.Empty;
        protected string _Footer = string.Empty;
        protected string _FromAddress = string.Empty;
        protected List<string> _ToAddresses = new List<string>();
        protected List<string> _CCAddresses = new List<string>();
        protected List<string> _BCCAddresses = new List<string>();
        protected NotificationType _NotificationType = NotificationType.Unknown;
        protected Dictionary<string, string> _MessageParameters = new Dictionary<string, string>();
        protected Dictionary<string, string> _SubjectParameters = new Dictionary<string, string>();
        protected DateTime _TimeQueuedUTC;
        protected List<Notification> _Notifications = new List<Notification>();
        protected bool _Enabled = false;
        protected PrivateLabel _PrivateLabel;
        protected int _ZID = 0;
        protected string _MerchantUID = "";
        protected int _AgentID = 0;
        protected string _AgentUID = "";
        protected string _UserName = "";

        protected MerchantBrand _Brand = MerchantBrand.Meritus;

        public MerchantBrand Brand
        {
            get
            {
                return this._Brand;
            }
            set
            {
                this._Brand = value;
            }
        }

        public string Name
        {
            get
            {
                return this._Name;
            }
            set
            {
                this._Name = value;
            }
        }

        public string Header
        {
            get
            {
                return this._Header;
            }
            set
            {
                this._Header = value;
            }
        }

        public string Footer
        {
            get
            {
                return this._Footer;
            }
            set
            {
                this._Footer = value;
            }
        }

        public string FromAddress
        {
            get
            {
                return this._FromAddress;
            }
            set
            {
                this._FromAddress = value;
            }
        }

        public string ToAddresses
        {
            get 
            {
                return string.Join(";", this._ToAddresses);
            }
        }

        public string CCAddresses
        {
            get
            {
                return string.Join(";", this._CCAddresses);
            }
        }

        public string BccAddresses
        {
            get
            {
                return string.Join(";", this._BCCAddresses);
            }
        }

        public bool Enabled
        {
            get
            {
                return this._Enabled;
            }
            set
            {
                this._Enabled = value;
            }
        }

        public IEnumerable<Notification> Notifications
        {
            get
            {
                return this._Notifications;
            }
        }

        public NotificationType NotificationType
        {
            get
            {
                return this._NotificationType;
            }
            set
            {
                this._NotificationType = value;
            }
        }

        public Dictionary<string, string> MessageParameters
        {
            get { return this._MessageParameters; }
        }

        public Dictionary<string, string> SubjectParameters
        {
            get { return this._SubjectParameters; }
        }

        public PrivateLabel PrivateLabel
        {
            get
            {
                return this._PrivateLabel;
            }
        }

        public int ZID
        {
            get
            {
                return this._ZID;
            }
            set
            {
                this._ZID = value;
            }
        }

        public string MerchantUID
        {
            get
            {
                return this._MerchantUID;
            }
            set
            {
                this._MerchantUID = value;
            }
        }

        public int AgentID
        {
            get
            {
                return this._AgentID;
            }
            set
            {
                this._AgentID = value;
            }
        }

        public string AgentUID
        {
            get
            {
                return this._AgentUID;
            }
            set
            {
                this._AgentUID = value;
            }
        }

        public string UserName
        {
            get
            {
                return this._UserName;
            }
            set
            {
                this._UserName = value;
            }
        }

        public DateTime TimeQueuedUTC
        {
            get
            {
                return this._TimeQueuedUTC;
            }
            set
            {
                this._TimeQueuedUTC = value;
            }
        }

        public void AddRecipient(string email)
        {
            //if email string contains a ';' or ',', we'll assume that  
            //the caller is passing in multiple email addresses
            if (email.Contains(';'))
            {
                string[] emails = email.Split(';');
                this.AddRecipients(emails);
            }
            else if (email.Contains(','))
            {
                string[] emails = email.Split(',');
                this.AddRecipients(emails);
            }
            //check to see if the email address is valid
            else if (CommonUtility.Util.IsValidEmail(email))
            {
                //make sure we don't have the email in our list. 
                //if we already do then no need to add it
                if (!this._ToAddresses.Contains(email))
                    this._ToAddresses.Add(email);
            }
        }

        public void AddRecipients(string[] emails)
        {
            if(emails != null)
            {
                foreach (string email in emails)
                {
                    this.AddRecipient(email);
                }
            }
        }

        public void RemoveRecipient(string email)
        {
            if (this._ToAddresses.Contains(email))
            {
                this._ToAddresses.Remove(email);
            }
        }

        public void RemoveAllRecipients()
        {
            this._ToAddresses.Clear();
        }

        public void RemoveAllCCRecipients()
        {
            this._CCAddresses.Clear();
        }

        public void RemoveAllBccRecipients()
        {
            this._BCCAddresses.Clear();
        }

        public void AddCCRecipient(string email)
        {
            //if email string contains a ';' or ',', we'll assume that  
            //the caller is passing in multiple email addresses
            if (email.Contains(';'))
            {
                string[] emails = email.Split(';');
                this.AddCCRecipients(emails);
            }
            else if (email.Contains(','))
            {
                string[] emails = email.Split(',');
                this.AddCCRecipients(emails);
            }
            //check to see if the email address is valid
            else if (CommonUtility.Util.IsValidEmail(email))
            {
                //make sure we don't have the email in our list. 
                //if we already do then no need to add it
                if (!this._CCAddresses.Contains(email))
                    this._CCAddresses.Add(email);
            }
        }

        public void AddCCRecipients(string[] emails)
        {
            if (emails != null)
            {
                foreach (string email in emails)
                {
                    this.AddCCRecipient(email);
                }
            }
        }

        public void RemoveCCRecepient(string email)
        {
            if (this._CCAddresses.Contains(email))
            {
                this._CCAddresses.Remove(email);
            }
        }

        public void AddBccRecipient(string email)
        {
            //if email string contains a ';' or ',', we'll assume that  
            //the caller is passing in multiple email addresses
            if (email.Contains(';'))
            {
                string[] emails = email.Split(';');
                this.AddBccRecipients(emails);
            }
            else if (email.Contains(','))
            {
                string[] emails = email.Split(',');
                this.AddBccRecipients(emails);
            }
            //check to see if the email address is valid
            else if (CommonUtility.Util.IsValidEmail(email))
            {
                //make sure we don't have the email in our list. 
                //if we already do then no need to add it
                if (!this._BCCAddresses.Contains(email))
                    this._BCCAddresses.Add(email);
            }
        }

        public void AddBccRecipients(string[] emails)
        {
            if (emails != null)
            {
                foreach (string email in emails)
                {
                    this.AddBccRecipient(email);
                }
            }
        }

        public void RemoveBccRecipient(string email)
        {
            if (this._BCCAddresses.Contains(email))
            {
                this._BCCAddresses.Remove(email);
            }
        }

        public virtual void AddNotification(Notification notification)
        {
            if (notification != null)
            {
                this._Notifications.Add(notification);
            }
        }

        public virtual void AddMessage(INotificationMessage msg)
        {
            this._Messages.Add(msg);

            this.FillParameters(msg.Message, this._MessageParameters);

            this.FillParameters(msg.Subject, this._SubjectParameters);
        }

        public string GetMessage()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(this._Header);

            foreach (INotificationMessage msg in this._Messages)
            {
                sb.AppendLine(msg.Message);
            }

            sb.AppendLine(this._Footer);

            MatchEvaluator myEval = new MatchEvaluator(this.MessageReplace);
            string message = Regex.Replace(sb.ToString(), PARAM_REGX_PATTERN, myEval);
            
            return message;
        }

        public string GetSubject()
        {
            List<string> subjects = new List<string>();

            foreach (INotificationMessage msg in this._Messages)
            {
                subjects.Add(msg.Subject);
            }

            string subject = string.Join(" / ", subjects);

            MatchEvaluator myEval = new MatchEvaluator(this.SubjectReplace);
            subject = Regex.Replace(subject, PARAM_REGX_PATTERN, myEval);

            return subject;
        }
        //Modify Asheesh .tostring to Convert .tostring
        public void SetMessageParameter(object paramObj)
        {
            if (paramObj != null)
            {
                Type paramObjType = paramObj.GetType();
                
                PropertyInfo[] paramObjectPropertiesArray = paramObjType.GetProperties();

                foreach (PropertyInfo objProp in paramObjectPropertiesArray)
                {
                    if (this._MessageParameters.ContainsKey(objProp.Name))
                    {
                        this._MessageParameters[objProp.Name] = Convert.ToString(objProp.GetValue(paramObj, null));
                    }
                }
            }
        }

        public void SetMessageParameter(string paramKey, string paramValue)
        {
            if (this._MessageParameters.ContainsKey(paramKey))
            {
                this._MessageParameters[paramKey] = paramValue;
            }
        }

        public void SetSubjectParameter(object paramObj)
        {
            if (paramObj != null)
            {
                Type paramObjType = paramObj.GetType();

                PropertyInfo[] paramObjectPropertiesArray = paramObjType.GetProperties();

                foreach (PropertyInfo objProp in paramObjectPropertiesArray)
                {
                    if (this._SubjectParameters.ContainsKey(objProp.Name))
                    {
                        this._SubjectParameters[objProp.Name] = objProp.GetValue(paramObj, null).ToString();
                    }
                }
            }
        }

        public void SetSubjectParameter(string paramKey, string paramValue)
        {
            if (this._SubjectParameters.ContainsKey(paramKey))
            {
                this._SubjectParameters[paramKey] = paramValue;
            }
        }

        public void SetPrivateLabel(PrivateLabel pl)
        {
            this.SetMessageParameter(pl);
            this.SetSubjectParameter(pl);
            this._PrivateLabel = pl;
        }

        /// <summary>
        /// populates parameter dictionary based on parameters found in the input string
        /// </summary>
        /// <param name="input">input string to perform regex to identify parameters</param>
        /// <param name="parameters">dictionary where identified parameters will be added to</param>
        protected void FillParameters(string input, Dictionary<string, string> parameters)
        {
            //regex pattern ([[firstname]], [[lastname]], etc...) used to find parameters in the input string 
            var myRegex = new Regex(PARAM_REGX_PATTERN);

            //get all parameters in input string
            var matchesList = (from Match m in myRegex.Matches(input) select m.Value).ToList();

            foreach (string param in matchesList)
            {
                string paramName = param.Replace("[", "").Replace("]", "");

                //add parameter to dictionary if it does not exist
                if (!parameters.ContainsKey(paramName))
                {
                    parameters.Add(paramName, "");
                }
            }
        }

        protected string MessageReplace(Match m)
        {
            string mymatch = m.Value;
            mymatch = mymatch.Replace("[[", "").Replace("]]", "");

            return (this._MessageParameters.ContainsKey(mymatch)) ? this._MessageParameters[mymatch] : "";
        }

        protected string SubjectReplace(Match m)
        {
            string mymatch = m.Value;
            mymatch = mymatch.Replace("[[", "").Replace("]]", "");

            return (this._SubjectParameters.ContainsKey(mymatch)) ? this._SubjectParameters[mymatch] : "";
        }

    }
}
