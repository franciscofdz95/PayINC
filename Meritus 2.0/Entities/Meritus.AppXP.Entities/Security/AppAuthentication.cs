using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Security;

namespace Meritus.AppXP.Security
{
    public class AppAuthentication : Authentication
    {
        private int _ApplicationID = 0;

        public AppAuthentication()
        {
            this._Client = ClientType.ApplicationXP;
        }

        public int ApplicationID
        {
            get
            {
                return this._ApplicationID;
            }
            set
            {
                this._ApplicationID = value;
            }
        }

        public override void ReadAuthParams(IEnumerable<KeyValuePair<string, string[]>> authParams)
        {
            base.ReadAuthParams(authParams);

            int appId;

            foreach (KeyValuePair<string, string[]> keyval in authParams)
            {
                if (keyval.Key.Trim().ToLower().Equals("appid"))
                {
                    if (int.TryParse(keyval.Value[0], out appId))
                        this._ApplicationID = appId;
                }
            }
        }
    }
}
