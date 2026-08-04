using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Xml;
using PaymentXP.BusinessObjects.BorgunGateway;
using PaymentXP.BusinessObjects.Logging;

namespace PaymentXP.BusinessObjects.Borgun
{
    internal enum BorgunTransactionType : int
    {
        PURCHASE = 1,
        REFUND = 3,
        PARTIAL_REFUND = 4,
        PREAUTHORIZE = 5,
        VOID = 6
    }

    internal enum BorgunTerminal : int
    {
        ONE_TIME = 1,
        SECURE_3D = 2,
        RECURRING = 3,
        MOTO = 4
    }

    internal class ProcessorBorgun : Processor, iProcessor
    {
        private CreditCardTransaction m_creditCardTransaction = null;
        private BorgunGateway.Authorization _Proxy;

        private static readonly int Version = 1000;
        private static readonly int Processor = 2675;
        private static string _GatewayURL = "";
        private static int _GatewayURLId = 1;

        private static readonly Dictionary<string, string> _AllowedCurrency = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> _ActionCodes = new Dictionary<string, string>();

        static ProcessorBorgun()
        {
            try
            {
                // Fady Massoud 12/21/2017
                // PXP-3776  TLS 1.2 # For All Authorization platforms make TCP enabled
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                XPLogger.BorgunLog.Info("Initiating static Borgun parameters......");

                LoadAllowedCurrencies();

                LoadActionCodes();

                LoadActiveGateway();

                XPLogger.BorgunLog.Info("Static Borgun parameters initiated.");
            }
            catch (Exception ex)
            {

            }

        }

        private static void LoadAllowedCurrencies()
        {
            XPLogger.BorgunLog.Info("Loading Borgun currency codes......");

            //this should be loaded from the database
            _AllowedCurrency.Add("USD", "840"); //us dollar
            _AllowedCurrency.Add("EUR", "978"); //euro
            _AllowedCurrency.Add("GBP", "826"); //Pound sterling
            _AllowedCurrency.Add("DKK", "208"); //Danish krone
            _AllowedCurrency.Add("NOK", "578"); //Norwegian krone
            _AllowedCurrency.Add("SEK", "752"); //Swedish krona/kronor
            _AllowedCurrency.Add("CAD", "124"); //canadian dollar
            _AllowedCurrency.Add("CHF", "756"); //Swiss franc
            _AllowedCurrency.Add("JPY", "392"); //Japanese yen
            _AllowedCurrency.Add("AUD", "036"); //Australian dollar
            _AllowedCurrency.Add("PLN", "985"); //Polish złoty
            _AllowedCurrency.Add("ISK", "352"); //Icelandic króna

            XPLogger.BorgunLog.Info("Borgun currency codes loaded.");
        }

        private static void LoadActionCodes()
        {
            XPLogger.BorgunLog.Info("Loading Borgun action codes......");

            _ActionCodes.Add("000", "Accepted");
            _ActionCodes.Add("100", "Do not honor (Not accepted)");
            _ActionCodes.Add("101", "Expired card");
            _ActionCodes.Add("102", "Suspected card forgery (fraud)");
            _ActionCodes.Add("103", "Merchant call acquirer");
            _ActionCodes.Add("104", "Restricted card");
            _ActionCodes.Add("106", "Allowed PIN retries exceeded");
            _ActionCodes.Add("109", "Merchant not identified");
            _ActionCodes.Add("110", "Invalid amount");
            _ActionCodes.Add("111", "Invalid card numbe");
            _ActionCodes.Add("112", "PIN required");
            _ActionCodes.Add("116", "Not sufficient funds");
            _ActionCodes.Add("117", "Invalid PIN");
            _ActionCodes.Add("118", "Unknown card");
            _ActionCodes.Add("119", "Transaction not allowed to cardholder");
            _ActionCodes.Add("120", "Transaction not allowed to terminal");
            _ActionCodes.Add("121", "Exceeds limits to withdrawal");
            _ActionCodes.Add("125", "Card not valid");
            _ActionCodes.Add("126", "False PIN block");
            _ActionCodes.Add("129", "Suspected fraud");
            _ActionCodes.Add("130", "Invalid Track2");
            _ActionCodes.Add("131", "Invalid Expiration Date");
            _ActionCodes.Add("161", "DCC transaction not allowed to cardholder");
            _ActionCodes.Add("162", "DCC cardholder currency not supported");
            _ActionCodes.Add("163", "DCC exceeds time limit for withdrawal");
            _ActionCodes.Add("164", "DCC transaction not allowed to terminal");
            _ActionCodes.Add("165", "DCC not allowed to merchant");
            _ActionCodes.Add("166", "DCC unknown error");
            _ActionCodes.Add("200", "Do not honor");
            _ActionCodes.Add("201", "Card not valid");
            _ActionCodes.Add("202", "Suspected card forgery (fraud)");
            _ActionCodes.Add("203", "Merchant contact acquirer");
            _ActionCodes.Add("204", "Limited card");
            _ActionCodes.Add("205", "Merchant contact police");
            _ActionCodes.Add("206", "Allowed PIN-retries exceeded");
            _ActionCodes.Add("207", "Special occasion");
            _ActionCodes.Add("208", "Lost card");
            _ActionCodes.Add("209", "Stolen card");
            _ActionCodes.Add("210", "Suspected fraud");
            _ActionCodes.Add("902", "False transaction");
            _ActionCodes.Add("904", "Form error");
            _ActionCodes.Add("907", "Issuer not responding");
            _ActionCodes.Add("908", "Message cannot be routed");
            _ActionCodes.Add("909", "System error");
            _ActionCodes.Add("910", "Issuer did not respond");
            _ActionCodes.Add("911", "Issuer timed out");
            _ActionCodes.Add("912", "Issuer not reachable");
            _ActionCodes.Add("913", "Double transaction transmission");
            _ActionCodes.Add("914", "Original transaction can not be traced");
            _ActionCodes.Add("916", "Merchant not found");
            _ActionCodes.Add("950", "No financial record found for detail data");
            _ActionCodes.Add("951", "Batch already closed");
            _ActionCodes.Add("952", "Invalid batch number");
            _ActionCodes.Add("953", "Host timeout");
            _ActionCodes.Add("954", "Batch not closed");
            _ActionCodes.Add("955", "Merchant not active");
            _ActionCodes.Add("956", "Transaction number not unique");

            XPLogger.BorgunLog.Info("Borgun action codes loaded.");
        }

        private static void LoadActiveGateway()
        {
            SqlConnection conn = null;

            try
            {
                XPLogger.BorgunLog.Info("Loading active Borgun Gateway URL......");

                //sp_SelectActivePlatformAddress
                CommonUtility.Crypto crypto = new CommonUtility.Crypto();

                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new SqlConnection(connectionString);
                conn.Open();

                SqlCommand cmd = new SqlCommand();

                cmd.Connection = conn;
                cmd.CommandText = "sp_SelectActivePlatformAddress";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new System.Data.SqlClient.SqlParameter("@UID", AuthorizationPlatforms.Borgun));

                SqlDataReader rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    _GatewayURL = rdr["PostAddress"].ToString();
                    _GatewayURLId = CommonUtility.Util.if_i(rdr["PostAddressActive"], 1);
                }

                rdr.Close();

                XPLogger.BorgunLog.InfoFormat("Active Borgun Gateway URL: {0}", _GatewayURL);
                XPLogger.EmailInfoLog.InfoFormat("Active Borgun Gateway URL: {0} on Post Address ID [{1}]", _GatewayURL, _GatewayURLId);
            }
            catch (Exception ex)
            {
                XPLogger.BorgunLog.ErrorFormat("An Exception has occurred while loading Borgun Gateway URL: {0}", ex.Message);
                XPLogger.BorgunLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
            finally
            {
                if (conn != null)
                    conn.Close();
            }
        }

        private static void FailoverBorgunGateway()
        {
            SqlConnection conn = null;

            try
            {
                int postAddressActive = 1;

                if (_GatewayURLId == 1)
                    postAddressActive = 2;

                XPLogger.BorgunLog.InfoFormat("Failing over Borgun Gateway URL to active address ID [{0}]......", postAddressActive);

                CommonUtility.Crypto crypto = new CommonUtility.Crypto();
                string connectionString = string.Empty;
                connectionString = "Data Source=" + ConfigurationManager.AppSettings["TransDB_Server"].ToString() + ";";
                connectionString += "Initial Catalog=" + ConfigurationManager.AppSettings["TransDB_Database"].ToString() + ";";
                connectionString += "User ID=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_UserID"].ToString()) + ";";
                connectionString += "password=" + crypto.Decrypt(ConfigurationManager.AppSettings["TransDB_Password"].ToString()) + ";";

                conn = new SqlConnection(connectionString);
                conn.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.CommandText = "sp_UpdatePlatformsPostAddressActive";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@AuthPlatformUID", AuthorizationPlatforms.Borgun));
                cmd.Parameters.Add(new SqlParameter("@PostAddressActive", postAddressActive));

                if (cmd.ExecuteNonQuery() <= 0)
                {
                    XPLogger.BorgunLog.FatalFormat("Unable to fail over Borgun Gateway URL to active address ID [{0}].", postAddressActive);
                }
                else
                {
                    XPLogger.BorgunLog.InfoFormat("Borgun Gateway URL successed failed over to active address ID [{0}].", postAddressActive);

                    cmd.Parameters.Clear();
                    cmd.CommandText = "sp_SelectActivePlatformAddress";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@UID", AuthorizationPlatforms.Borgun));

                    SqlDataReader rdr = cmd.ExecuteReader();

                    if (rdr.Read())
                    {
                        lock (_GatewayURL)
                        {
                            _GatewayURL = rdr["PostAddress"].ToString();
                            _GatewayURLId = CommonUtility.Util.if_i(rdr["PostAddressActive"], 1);
                        }
                    }

                    XPLogger.BorgunLog.InfoFormat("Active Borgun Gateway URL: {0}", _GatewayURL);

                    rdr.Close();

                    //send email notfication
                    XPLogger.EmailInfoLog.InfoFormat("Borgun Gateway successfully failed over to active address ID [{0}] on URL {1}.", postAddressActive, _GatewayURL);
                }
            }
            catch (SqlException ex)
            {
                XPLogger.BorgunLog.ErrorFormat("An SqlException has occurred while failing over Borgun Gateway URL: {0}", ex.Message);
                XPLogger.BorgunLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
            catch (Exception ex)
            {
                XPLogger.BorgunLog.ErrorFormat("An Exception has occurred while failing over Borgun Gateway URL: {0}", ex.Message);
                XPLogger.BorgunLog.FatalFormat("Stack Trace: {0}", ex.StackTrace);
            }
            finally
            {
                if (conn != null)
                    conn.Close();
            }
        }

        public ProcessorBorgun(CreditCardTransaction transaction)
            : base(transaction)
        {
            Initialize(transaction, true);
        }

        public ProcessorBorgun(CreditCardTransaction transaction, bool dummyAction)
            : base(transaction, dummyAction)
        {
            Initialize(transaction, dummyAction);
        }

        private void Initialize(CreditCardTransaction transaction, bool dummyAction)
        {
            if (transaction.Merchant.AvailableCardCurrencies.Count == 0)
            {
                XPLogger.BorgunLog.ErrorFormat("Merchant ID [{0}] is not configured to process card currencies.", transaction.Merchant.ID);
                XPLogger.BorgunLog.FatalFormat("Credit card transaction ID [{0}] failed.", transaction.TransID);

                throw new Exception(string.Format("Merchant ID [{0}] is not configured to process card currencies.", transaction.Merchant.ID));
            }
            else
            {
                //since Borgun only supports single-currency per merchant we can derive
                //the currency code from the first or any card currency
                transaction.Currency = _AllowedCurrency[transaction.Merchant.AvailableCardCurrencies[0].CurrencyCode];
            }

            //IEnumerable<MerchantCardCurrency> availCardServices = from cardCurrency in transaction.Merchant.AvailableCardCurrencies 
            //                                                      where cardCurrency.CardType == transaction.CardType 
            //                                                      select cardCurrency;

            //if the transaction card type is not supported/configured for the merchant card currency then go 
            //ahead and throw and exception
            if (transaction.Merchant.AvailableCardCurrencies.Where(p => p.CardType == transaction.CardType).Count() == 0)
            {
                XPLogger.BorgunLog.ErrorFormat("Card type [{0}] not supported for this transaction.", transaction.CardType.GetHashCode());
                XPLogger.BorgunLog.FatalFormat("Credit card transaction ID [{0}] failed.", transaction.TransID);

                throw new Exception("Card type not supported for this transaction.");
            }



            this.m_creditCardTransaction = transaction;
            this.DummyAction = dummyAction;

            XPLogger.BorgunLog.InfoFormat("Borgun Processor in Dummy Action: {0}", dummyAction);

            //set terminal id for borgun. set to recurring if no cvv is provided, moto if classification is set to '08', 
            //otherwise one-time charge 
            if (string.IsNullOrEmpty(this.m_creditCardTransaction.CardCVV2))
                this.m_creditCardTransaction.TerminalID = BorgunTerminal.RECURRING.GetHashCode().ToString();
            else if (m_creditCardTransaction.Merchant.Classification == "08")
                this.m_creditCardTransaction.TerminalID = BorgunTerminal.MOTO.GetHashCode().ToString();
            else
                this.m_creditCardTransaction.TerminalID = BorgunTerminal.ONE_TIME.GetHashCode().ToString();

            //set the terminal id to 3 for recurring payments
            XPLogger.BorgunLog.InfoFormat("Borgun Terminal ID: {0}", this.m_creditCardTransaction.TerminalID);

            this._Proxy = new BorgunGateway.Authorization();
            this._Proxy.Credentials = new NetworkCredential(transaction.Merchant.HostUserName, transaction.Merchant.HostPassword);
            this._Proxy.PreAuthenticate = true;
            this._Proxy.Url = _GatewayURL;
        }

        #region iProcessor Members

        public ResponseCC AuthOnly()
        {
            XPLogger.BorgunLog.Info("Executing authorization......");

            ResponseCC response = new ResponseCC();

            try
            {
                StringBuilder xml = new StringBuilder();

                xml.Append("<?xml version='1.0' encoding='utf-8'?>");
                xml.Append("<getAuthorization>");
                xml.AppendFormat("<Version>{0}</Version>", Version);
                xml.AppendFormat("<Processor>{0}</Processor>", Processor);
                xml.AppendFormat("<MerchantID>{0}</MerchantID>", this.m_creditCardTransaction.Merchant.AuthPlatformMid);
                xml.AppendFormat("<TerminalID>{0}</TerminalID>", this.m_creditCardTransaction.TerminalID);
                xml.AppendFormat("<TransType>{0}</TransType>", BorgunTransactionType.PREAUTHORIZE.GetHashCode());

                xml.AppendFormat("<TrAmount>{0}</TrAmount>", GetCurrencyAmount(this.m_creditCardTransaction.Amount, this.m_creditCardTransaction.Currency));

                xml.AppendFormat("<TrCurrency>{0}</TrCurrency>", this.m_creditCardTransaction.Currency);
                xml.AppendFormat("<DateAndTime>{0}</DateAndTime>", this.m_creditCardTransaction.PostedDate.ToString("yyMMddHHmmss"));
                xml.AppendFormat("<PAN>{0}</PAN>", this.m_creditCardTransaction.CardNumber);
                xml.AppendFormat("<ExpDate>{0}</ExpDate>", this.m_creditCardTransaction.CardExpDateYYMM);
                xml.AppendFormat("<RRN>M{0}</RRN>", this.m_creditCardTransaction.TransID.ToString().PadLeft(11, '0'));
                xml.AppendFormat("<CVC2>{0}</CVC2>", this.m_creditCardTransaction.CardCVV2);
                xml.Append("</getAuthorization>");

                string xmlStr = xml.ToString();

                XPLogger.BorgunLog.Info("Authorization Request:");
                XPLogger.LogXml(XPLogger.BorgunLog, MaskCCLogData(xmlStr));

                xmlStr = this._Proxy.getAuthorization(xmlStr);

                XPLogger.BorgunLog.Info("Authorization Response:");
                XPLogger.LogXml(XPLogger.BorgunLog, MaskCCLogData(xmlStr));

                response = this.ParseResponse(xmlStr, BorgunTransactionType.PREAUTHORIZE);
            }
            catch (Exception ex)
            {
                XPLogger.BorgunLog.ErrorFormat("Credit card transaction ID [{0}] failed.", this.m_creditCardTransaction.TransID);
                XPLogger.BorgunLog.ErrorFormat("An Exception has occurred while sending an Authorization request: {0}", ex.Message);
                XPLogger.BorgunLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                //switch gateway
                FailoverBorgunGateway();
            }

            XPLogger.BorgunLog.Info("Authorization complete.");

            return response;
        }

        public ResponseCC AuthTicket()
        {
            return AuthOnly();
        }

        public ResponseCC Void()
        {
            XPLogger.BorgunLog.Info("Processing void......");

            //do a dummy void here. trans will fall off in XX days.
            ResponseCC response = new ResponseCC();

            try
            {
                //try to void the transaction with borgun
                StringBuilder xml = new StringBuilder();

                xml.Append("<?xml version='1.0' encoding='utf-8'?>");
                xml.Append("<cancelAuthorization>");
                xml.AppendFormat("<Version>{0}</Version>", Version);
                xml.AppendFormat("<Processor>{0}</Processor>", Processor);
                xml.AppendFormat("<MerchantID>{0}</MerchantID>", this.m_creditCardTransaction.Merchant.AuthPlatformMid);
                xml.AppendFormat("<TerminalID>{0}</TerminalID>", this.m_creditCardTransaction.TerminalID);
                xml.Append("<TransType>1</TransType>");
                xml.AppendFormat("<TrAmount>{0}</TrAmount>", GetCurrencyAmount(this.m_creditCardTransaction.Amount, this.m_creditCardTransaction.Currency));
                xml.AppendFormat("<TrCurrency>{0}</TrCurrency>", this.m_creditCardTransaction.Currency);
                xml.AppendFormat("<DateAndTime>{0}</DateAndTime>", this.m_creditCardTransaction.OriginalPostedDate.ToString("yyMMddHHmmss"));
                xml.AppendFormat("<PAN>{0}</PAN>", this.m_creditCardTransaction.CardNumber);
                xml.AppendFormat("<ExpDate>{0}</ExpDate>", this.m_creditCardTransaction.CardExpDateYYMM);
                xml.AppendFormat("<RRN>{0}</RRN>", this.m_creditCardTransaction.ResponseTransID);
                xml.AppendFormat("<AuthCode>{0}</AuthCode>", this.m_creditCardTransaction.AuthCode);
                xml.Append("</cancelAuthorization>");

                string xmlStr = xml.ToString();

                XPLogger.BorgunLog.Info("Void Request:");
                XPLogger.LogXml(XPLogger.BorgunLog, MaskCCLogData(xmlStr));

                xmlStr = this._Proxy.cancelAuthorization(xmlStr);

                XPLogger.BorgunLog.Info("Void Response:");
                XPLogger.LogXml(XPLogger.BorgunLog, MaskCCLogData(xmlStr));

                response = this.ParseResponse(xmlStr, BorgunTransactionType.VOID);
            }
            catch (Exception ex)
            {
                XPLogger.BorgunLog.ErrorFormat("Credit card transaction ID [{0}] failed.", this.m_creditCardTransaction.TransID);
                XPLogger.BorgunLog.ErrorFormat("An Exception has occurred while sending a Void request: {0}", ex.Message);
                XPLogger.BorgunLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                //switch gateway
                FailoverBorgunGateway();
            }

            //always return a successful void so that transaction status can be marked as void
            //and settlement will not take place for the auth
            response.StatusID = Constant.RESULT_SUCCESS;
            response.ResponseCode = "00";

            XPLogger.BorgunLog.Info("Void complete.");

            return response;
        }

        public ResponseCC Credit()
        {
            XPLogger.BorgunLog.Info("Processing credit......");

            ResponseCC response = new ResponseCC();

            if (!this.DummyAction)
            {
                try
                {
                    //try to credit with borgun
                    StringBuilder xml = new StringBuilder();

                    xml.Append("<?xml version='1.0' encoding='utf-8'?>");
                    xml.Append("<getAuthorization>");
                    xml.AppendFormat("<Version>{0}</Version>", Version);
                    xml.AppendFormat("<Processor>{0}</Processor>", Processor);
                    xml.AppendFormat("<MerchantID>{0}</MerchantID>", this.m_creditCardTransaction.Merchant.AuthPlatformMid);
                    xml.AppendFormat("<TerminalID>{0}</TerminalID>", this.m_creditCardTransaction.TerminalID);
                    xml.AppendFormat("<TransType>{0}</TransType>", BorgunTransactionType.REFUND.GetHashCode());
                    xml.AppendFormat("<TrAmount>{0}</TrAmount>", GetCurrencyAmount(this.m_creditCardTransaction.Amount, this.m_creditCardTransaction.Currency));
                    xml.AppendFormat("<TrCurrency>{0}</TrCurrency>", this.m_creditCardTransaction.Currency);
                    xml.AppendFormat("<DateAndTime>{0}</DateAndTime>", this.m_creditCardTransaction.OriginalPostedDate.ToString("yyMMddHHmmss"));
                    xml.AppendFormat("<PAN>{0}</PAN>", this.m_creditCardTransaction.CardNumber);
                    xml.AppendFormat("<RRN>{0}</RRN>", this.m_creditCardTransaction.ResponseTransID);
                    xml.AppendLine("</getAuthorization>");

                    string xmlStr = xml.ToString();

                    XPLogger.BorgunLog.Info("Credit Request:");
                    XPLogger.LogXml(XPLogger.BorgunLog, MaskCCLogData(xmlStr));

                    xmlStr = this._Proxy.getAuthorization(xmlStr);

                    XPLogger.BorgunLog.Info("Credit Response:");
                    XPLogger.LogXml(XPLogger.BorgunLog, MaskCCLogData(xmlStr));

                    response = this.ParseResponse(xmlStr, BorgunTransactionType.REFUND);
                }
                catch (Exception ex)
                {
                    XPLogger.BorgunLog.ErrorFormat("Credit card transaction ID [{0}] failed.", this.m_creditCardTransaction.TransID);
                    XPLogger.BorgunLog.ErrorFormat("An Exception has occurred while sending a Credit request: {0}", ex.Message);
                    XPLogger.BorgunLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                    //switch gateway
                    FailoverBorgunGateway();
                }
            }
            else
            {
                //dummy credit
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ResponseMessage = "APPROVED";
            }

            XPLogger.BorgunLog.Info("Credit complete.");
            return response;
        }

        public ResponseCC Settle()
        {
            XPLogger.BorgunLog.Info("Processing settle......");

            ResponseCC response = new ResponseCC();

            if (!this.DummyAction)
            {
                try
                {
                    // this is the actual batch settlement
                    StringBuilder xml = new StringBuilder();

                    xml.Append("<?xml version='1.0' encoding='utf-8'?>");
                    xml.Append("<getAuthorization>");
                    xml.AppendFormat("<Version>{0}</Version>", Version);
                    xml.AppendFormat("<Processor>{0}</Processor>", Processor);
                    xml.AppendFormat("<MerchantID>{0}</MerchantID>", this.m_creditCardTransaction.Merchant.AuthPlatformMid);
                    xml.AppendFormat("<TerminalID>{0}</TerminalID>", this.m_creditCardTransaction.TerminalID);
                    xml.AppendFormat("<TransType>{0}</TransType>", BorgunTransactionType.PURCHASE.GetHashCode());
                    xml.AppendFormat("<TrAmount>{0}</TrAmount>", GetCurrencyAmount(this.m_creditCardTransaction.Amount, this.m_creditCardTransaction.Currency));
                    xml.AppendFormat("<TrCurrency>{0}</TrCurrency>", this.m_creditCardTransaction.Currency);
                    xml.AppendFormat("<DateAndTime>{0}</DateAndTime>", this.m_creditCardTransaction.PostedDate.ToString("yyMMddHHmmss"));
                    xml.AppendFormat("<PAN>{0}</PAN>", this.m_creditCardTransaction.CardNumber);
                    xml.AppendFormat("<ExpDate>{0}</ExpDate>", this.m_creditCardTransaction.CardExpDateYYMM);
                    xml.AppendFormat("<RRN>{0}</RRN>", this.m_creditCardTransaction.ResponseTransID);

                    //since we're actually doing a capture on an auth transaction, there's no
                    //need to provide the cvv. we couldn't even provide a cvv in any case
                    //since we never store the cvv
                    //xml.AppendFormat("<CVC2></CVC2>", this.m_creditCardTransaction.CardCVV2);

                    xml.AppendFormat("<AuthCode>{0}</AuthCode>", this.m_creditCardTransaction.AuthCode);
                    xml.Append("</getAuthorization>");

                    string xmlStr = xml.ToString();

                    XPLogger.BorgunLog.Info("Settle Request:");
                    XPLogger.LogXml(XPLogger.BorgunLog, MaskCCLogData(xmlStr));

                    xmlStr = this._Proxy.getAuthorization(xmlStr);

                    XPLogger.BorgunLog.Info("Settle Response:");
                    XPLogger.LogXml(XPLogger.BorgunLog, MaskCCLogData(xmlStr));

                    response = this.ParseResponse(xmlStr, BorgunTransactionType.PURCHASE);
                }
                catch (Exception ex)
                {
                    XPLogger.BorgunLog.ErrorFormat("Credit card transaction ID [{0}] failed.", this.m_creditCardTransaction.TransID);
                    XPLogger.BorgunLog.ErrorFormat("An Exception has occurred while sending a Settle request: {0}", ex.Message);
                    XPLogger.BorgunLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                    //switch gateway
                    FailoverBorgunGateway();
                }
            }
            else
            {
                //dummy settle
                response.StatusID = Constant.RESULT_SUCCESS;
                response.ResponseMessage = "APPROVED";
            }

            XPLogger.BorgunLog.Info("Settle complete.");
            return response;
        }

        public ResponseCC Rebill()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC BlindCredit()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC GatewayCheck()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC TimeOutReversal()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC AuthReversal()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_AuthOnly()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_AuthTicket()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_Void()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_Settle()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Debit_Return()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public bool IsSettleCheck()
        {
            if (string.IsNullOrEmpty(m_creditCardTransaction.SettleDate))
                return false;
            else
                return true;
        }

        public ResponseCC VoidCreditCheck()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Order()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC AuthOrder()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        #endregion

        #region iProcessor Members


        public ResponseCC GetInfo()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public ResponseCC Finalize()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        #endregion


        private ResponseCC ParseResponse(string xmlResponse, BorgunTransactionType transType)
        {
            ResponseCC response = new ResponseCC();
            DateTime parsedDT;

            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlResponse);
                XmlElement root = doc.DocumentElement;

                switch (transType)
                {
                    case BorgunTransactionType.PREAUTHORIZE:
                    case BorgunTransactionType.PURCHASE:
                    case BorgunTransactionType.REFUND:

                        XPLogger.BorgunLog.Info("Parsing authorization response......");

                        if (root.SelectSingleNode("/getAuthorizationReply/ActionCode") != null)
                        {
                            if (DateTime.TryParseExact(this.GetXmlElementText(root, "/getAuthorizationReply/DateAndTime"), "yyMMddHHmmss", new CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out parsedDT))
                                response.PostedDate = parsedDT;

                            response.ReferenceNumber = this.GetXmlElementText(root, "/getAuthorizationReply/Transaction");
                            response.ResponseMessage = this.GetXmlElementText(root, "/getAuthorizationReply/Message");
                            response.ResponseTransactionID = this.GetXmlElementText(root, "/getAuthorizationReply/RRN");
                            response.CardNumber = this.GetXmlElementText(root, "/getAuthorizationReply/PAN");
                            response.ResponseCode = this.GetXmlElementText(root, "/getAuthorizationReply/ActionCode");
                            response.TransactionAmount = CommonUtility.Util.if_dec(this.GetXmlElementText(root, "/getAuthorizationReply/TrAmount"), 0.00M);

                            //batch id??

                            //card type??

                            if (response.ResponseCode == "000")
                            {
                                response.StatusID = Constant.RESULT_SUCCESS;
                                response.AuthorizationCode = this.GetXmlElementText(root, "/getAuthorizationReply/AuthCode");
                                response.ResponseCode = "00";

                                if (response.ResponseMessage == string.Empty)
                                    response.ResponseMessage = Constant.RESULTMSG_SUCCESS;
                            }
                            else
                            {
                                if (response.ResponseMessage == string.Empty)
                                    response.ResponseMessage = CommonUtility.Util.if_s(_ActionCodes[response.ResponseCode], "");

                                response.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                            }

                            XPLogger.BorgunLog.Info("Authorization response parsed.");
                        }
                        else
                        {
                            response.StatusID = Constant.RESULT_UNKNOWN;
                            response.ResponseMessage = "Transaction failed";

                            XPLogger.BorgunLog.Warn("Failed to parse Authorization response: No Borgun action code returned.");
                        }

                        break;

                    case BorgunTransactionType.VOID:

                        XPLogger.BorgunLog.Info("Parsing void response......");

                        if (root.SelectSingleNode("/cancelAuthorizationReply/ActionCode") != null)
                        {
                            if (DateTime.TryParseExact(this.GetXmlElementText(root, "/cancelAuthorizationReply/DateAndTime"), "yyMMddHHmmss", new CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out parsedDT))
                                response.PostedDate = parsedDT;

                            response.ResponseTransactionID = this.GetXmlElementText(root, "/cancelAuthorizationReply/RRN");
                            response.CardNumber = this.GetXmlElementText(root, "/cancelAuthorizationReply/PAN");
                            response.ResponseCode = this.GetXmlElementText(root, "/cancelAuthorizationReply/ActionCode");
                            response.TransactionAmount = CommonUtility.Util.if_dec(this.GetXmlElementText(root, "/cancelAuthorizationReply/TrAmount"), 0.00M);

                            if (response.ResponseCode == "000")
                            {
                                response.StatusID = Constant.RESULT_SUCCESS;
                                response.AuthorizationCode = this.GetXmlElementText(root, "/cancelAuthorizationReply/AuthCode");
                                response.ResponseCode = "00";

                                if (response.ResponseMessage == string.Empty)
                                    response.ResponseMessage = Constant.RESULTMSG_SUCCESS;
                            }
                            else
                            {
                                if (response.ResponseMessage == string.Empty)
                                    response.ResponseMessage = CommonUtility.Util.if_s(_ActionCodes[response.ResponseCode], "");

                                response.StatusID = Constant.RESULT_PROVIDER_DENIAL;
                            }

                            XPLogger.BorgunLog.Info("Void response parsed.");
                        }
                        else
                        {
                            response.StatusID = Constant.RESULT_UNKNOWN;
                            response.ResponseMessage = "Transaction failed";

                            XPLogger.BorgunLog.Warn("Failed to parse Void response: No Borgun action code returned.");
                        }

                        break;

                    default:
                        XPLogger.BorgunLog.WarnFormat("Unknown Borgun Transaction type [{0}].", transType.GetHashCode());
                        break;
                }
            }
            catch (Exception ex)
            {
                response.StatusID = Constant.RESULT_UNKNOWN;
                response.ResponseMessage = "Failed to parse transaction response.";

                XPLogger.BorgunLog.ErrorFormat("An Exception has occurred while parsing Borgun response: {0}", ex.Message);
                XPLogger.BorgunLog.ErrorFormat("Stack Trace: {0}", ex.StackTrace);
                XPLogger.BorgunLog.FatalFormat("Credit card transaction ID [{0}] failed.", this.m_creditCardTransaction.TransID);
            }

            return response;
        }

        private string GetXmlElementText(XmlElement root, string path)
        {
            return root.SelectSingleNode(path) != null ? root.SelectSingleNode(path).InnerText : string.Empty;
        }

        private static string GetXmlText(XmlElement root, string path)
        {
            return root.SelectSingleNode(path) != null ? root.SelectSingleNode(path).InnerText : string.Empty;
        }

        private int GetCurrencyAmount(decimal amount, string currencyCode)
        {
            //752 = SEK = Swedish krona
            //392 = JPY = Yen
            //352 = ISK = Icelandic krona
            if (currencyCode == "752" || currencyCode == "392" || currencyCode == "352")
            {
                return (int)amount;
            }

            return (int)(amount * 100);
        }

        /// <summary>
        /// masks sensitive data for logging
        /// </summary>
        /// <param name="xml">log string to mask</param>
        /// <returns>masked string</returns>
        private string MaskCCLogData(string xml)
        {
            //shows only the last 4 digits of a PAN in the log files
            if (!string.IsNullOrEmpty(this.m_creditCardTransaction.CardNumber) && this.m_creditCardTransaction.CardNumber.Length > 4)
                xml = xml.Replace(string.Format("<PAN>{0}</PAN>", this.m_creditCardTransaction.CardNumber), string.Format("<PAN>*********{0}</PAN>", this.m_creditCardTransaction.CardNumber.Substring(this.m_creditCardTransaction.CardNumber.Length - 4)));

            //mask the cvv and exp date
            xml = xml.Replace(string.Format("<CVC2>{0}</CVC2>", this.m_creditCardTransaction.CardCVV2), "<CVC2>***</CVC2>");
            xml = xml.Replace(string.Format("<ExpDate>{0}</ExpDate>", this.m_creditCardTransaction.CardExpDateYYMM), "<ExpDate>****</ExpDate>");

            return xml;
        }




        public ResponseCC Credit_Auth(TransTypeID transTypeID)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Fady Massoud
        /// PXP-11104 VPR 10/30/2019 
        /// </summary>
        /// <returns></returns>
        public ResponseCC Credit_Reversal()
        {
            return new ResponseCC() { StatusID = Constants.RESULT_SYSTEM_ERROR, ResponseMessage = "CREDIT REVERSAL NOT ALLOWED ON THIS TRANSACTION", ResponseCode = "519" };
        }
    }
}
