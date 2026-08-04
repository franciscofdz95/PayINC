using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PaymentXP.BusinessObjects.Api
{

    public enum eReportErrorList : int
    {
        InvalidLogin = 1,
        InvalidInvalidParams = 2,
        RequiredParamsMissing = 3,
        UnknownError = 99
    }

    [Serializable]
    public class ApiErrors
    {
        public ApiErrors()
        {

        }

        private int status;

        public int Status
        {
            get { return status; }
            set { status = value; }
        }

        private string errorMessage;

        public string ErrorMessage
        {
            get { return errorMessage; }
            set { errorMessage = value; }
        }

        List<string> devErrorList;

        public List<string> DevErrorList
        {
            get { return devErrorList; }
            set { devErrorList = value; }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            if (this.DevErrorList != null && this.DevErrorList.Count > 0)
            {
                sb.Append(": ");
                foreach (string str in this.DevErrorList)
                {
                    if (!String.IsNullOrEmpty(str))
                    {
                        sb.Append(str + ",");
                    }
                }
            }


            Dictionary<string, string> di = new Dictionary<string, string>();

            di.Add("StatusID", this.status.ToString());
            di.Add("ResponseMessage", string.Format("{0}{1}", ErrorMessage, sb.ToString()));

            return CommonUtility.Util.UriDictToString_NoQuestionMark(di);
        }

    }

}
