using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Client;
using PaymentXP.BusinessObjects.Logging;
using Tsys.Sierra1080.Gateway;

namespace TsysTestApp.Certification
{
    public delegate void LogEventHandler(string log);

    public enum CertificationCardType
    {
        Visa = 1,
        MasterCard = 2,
        Amex = 3,
        Discover = 4,
        JCB = 5,
        Diners = 6,
    }

    internal abstract class TsysCertification : IDisposable
    {
        //TAS test card numbers
        //VISA
        public const string VISA_CARD_NUMBER = "4012000098765439";
        public const string VISA_CARD_EXP_MMYY = "1220";
        public const string VISA_CARD_CVV = "999";
        public const string VISA_TRACK_DATA = "4012000098765439=20121011796251900000";

        //MC
        public const string MC_CARD_NUMBER = "5499740000000057";
        public const string MC_CARD_EXP_MMYY = "1220";
        public const string MC_CARD_CVV = "998";
        public const string MC_TRACK_DATA = "5499740000000057=201210100000";

        //AMEX
        public const string AMEX_CARD_NUMBER = "371449635392376";
        public const string AMEX_CARD_EXP_MMYY = "1220";
        public const string AMEX_CARD_CVV = "9997";
        public const string AMEX_TRACK_DATA = "371449635392376=201210100000";

        //DISCOVER
        public const string DI_CARD_NUMBER = "6011000993026909";
        public const string DI_CARD_EXP_MMYY = "1220";
        public const string DI_CARD_CVV = "996";
        public const string DI_TRACK_DATA = "6011000993026909=201210100000";

        //DINERS
        public const string DINERS_CARD_NUMBER = "30551555151618";
        public const string DINERS_CARD_EXP_MMYY = "1220";
        public const string DINERS_CARD_CVV = "996";
        public const string DINERS_TRACK_DATA = "30551555151618=201210100000";

        //JCB
        public const string JCB_CARD_NUMBER = "3530142019945859";
        public const string JCB_CARD_EXP_MMYY = "1220";
        public const string JCB_CARD_CVV = "996";
        public const string JCB_TRACK_DATA = "3530142019945859=201210100000";

        //DEBIT
        public const string DEBIT_TRACK_DATA = "4012000098765439=20121011796251900000";
        public const string DEBIT_PIN_BLOCK = "623F36B53CC18393000000008F000021";

        public event LogEventHandler OnLogEvent;
        
        //for logging purposes
        protected ILogging _Logger = new Log();

        //connection params to certification test servers
        //settlement end point
        protected string _SettlementServerHostName = "";
        protected int _SettlementServerPort = 0;
        
        //auth end point
        protected string _AuthServerUrl = "";

        protected ITsysClient _SettlementClient;
        protected GatewayProxy _TsysAuthGateway;

        public TsysCertification()
        {

        }

        public TsysCertification(ILogging log)
        {
            this._Logger = log;
        }

        public string SettlementServerHostName
        {
            get
            {
                return this._SettlementServerHostName;
            }
        }

        public int SettlementServerPort
        {
            get
            {
                return this._SettlementServerPort;
            }
        }

        public string AuthServerUrl
        {
            get
            {
                return this._AuthServerUrl;
            }
        }

        protected virtual void LogEvent(string log)
        {
            if(OnLogEvent != null)
            {
                OnLogEvent(log);
            }
        }

        public abstract void ExecuteCertification();

        public abstract void Dispose();
    }
}
