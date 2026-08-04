using PaymentXP.BusinessObjects.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Client;

namespace TsysTestApp.Certification
{
    /// <summary>
    /// L3 certification scripts for Tsys. this class follows the L3 scripts from 
    /// Gen2 Script v 2.0.xlsx (Level III tab from excel file) provided by tsys 
    /// certification team
    /// </summary>
    internal class Level3Certification : TsysCertification
    {

        //constants for L3 certification

        public Level3Certification(string settlementHostName, int settlementPort, string authServerUrl)
            : base()
        {
            this._SettlementServerHostName = settlementHostName;
            this._SettlementServerPort = settlementPort;
            this._AuthServerUrl = authServerUrl;
        }

        public Level3Certification(string settlementHostName, int settlementPort, string authServerUrl, ILogging log)
            : base(log)
        {
            this._SettlementServerHostName = settlementHostName;
            this._SettlementServerPort = settlementPort;
            this._AuthServerUrl = authServerUrl;
        }

        public override void ExecuteCertification()
        {

        }

        public override void Dispose()
        {
            try
            {
                if(this._SettlementClient != null)
                {
                    this._SettlementClient.Dispose();
                }
            }
            catch
            {
                //no need to handle exceptions
            }
        }

        private void ExecuteAuthorizations()
        {

        }

        private void ExecuteSettlements()
        {
            //initialize 1081 client connection
        }

        private void Init1052Connection()
        {
            this._SettlementClient = new Tsys1081Client(this._SettlementServerHostName, this._SettlementServerPort, true, this._Logger);


        }


    }
}
