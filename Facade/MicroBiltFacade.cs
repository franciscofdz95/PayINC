using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.Text;
using PaymentXP.BusinessObjects;
using PaymentXP.DataObjects;


namespace PaymentXP.Facade
{

    public class MicroBiltFacade
    {

        private string _MemberId = null;
        private string _MemberPwd = null;
        private string _EndPoint = null;

        public MicroBiltFacade()
        {
            this._MemberId = ConfigurationManager.AppSettings["MicroBilt_MemberId"];
            this._MemberPwd = ConfigurationManager.AppSettings["MicroBilt_MemberPwd"];
            this._EndPoint = ConfigurationManager.AppSettings["MicroBilt_RVD_URL"];
        }


        public MBResponse ProcessRequest(AchTransaction item)
        {
            // instantiate request
            MBRequest req = new PaymentXP.BusinessObjects.MBRequest(Convert.ToInt32(item.MerchantID), item.TransID, FraudXPPaymentType.ACH)
            {
                accountType = BankAccountType.Checking,
                Amount = item.Amount,
                ContactAddress = item.BillingAddress,
                ContactCity = item.BillingCity,
                ContactCountry = item.BillingCountry,
                ContactFirstName = item.BillingFirstName,
                ContactLastName = item.BillingLastName,
                ContactPhoneNumber = item.BillingPhone,
                ContactPhoneType = "1", // ?????
                ContactState = item.BillingState,
                ContactZip = item.BillingZip,
                FraudXPCostID = eFraudXPCost.Tier3,  // change this accordingly
                LicenseNumber = "",
                LicenseState = "",
                RequestType = eMBRequestType.rVdPlus,
                RoutingNumber = item.RoutingNumber,
                AccountNumber = item.AccountNumber,
                CheckNumber = CommonUtility.Util.if_i(item.CheckNumber, 0)
            };

            // submit request and get response.
            return this.ProcessRequest(req);
        }

        public MBResponse ProcessRequest(MBRequest req)
        {

            try
            {
                // take our object, and convert it to Microbilt's format
                MicroBiltRVD.MBRVDRq_Type request = this.MBRequestToObject(req);

                // serialize data for storage
                req.RequestXML = this.ToSerialized<MicroBiltRVD.MBRVDRq_Type>(request);

                // save request to database.
                DataMicroBilt.InsertMicroBiltRequest(req);

                // submit call to MicroBilt itself

                var myBinding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);
                myBinding.Security.Mode = BasicHttpSecurityMode.Transport;
                var myEndpointAddress = new EndpointAddress(this._EndPoint);


                //MicroBiltRVD.MicroBiltMBRVDWorkflowClient wfc = new MicroBiltRVD.MicroBiltMBRVDWorkflowClient("MicroBilt", this._EndPoint);
                MicroBiltRVD.MicroBiltMBRVDWorkflowClient wfc = new MicroBiltRVD.MicroBiltMBRVDWorkflowClient(myBinding, myEndpointAddress);
                MicroBiltRVD.MBRVDRs_Type response = wfc.GetReport(request);

                // convert Microbilt's object to our response
                MBResponse resp = this.ObjectToMBResponse(response, req.ZID, req.TransID, req.MicroBiltRequestID);
                resp.efraudxpcost = req.FraudXPCostID;

                // serialize response for storage
                resp.ResponseXML = this.ToSerialized<MicroBiltRVD.MBRVDRs_Type>(response);

                // insert response into database.
                DataMicroBilt.InsertMicroBiltResponse(resp);

                // return our object.
                return resp;
            }
            catch (Exception ex)
            {
                return null;
            }



        }

        private MBResponse ObjectToMBResponse(MicroBiltRVD.MBRVDRs_Type response, int zid, long transid, int microbiltrequestid)
        {
            MBResponse r = null;
            if (response != null)
            {


                r = new MBResponse(zid, transid, microbiltrequestid);


                MicroBiltRVD.DECISIONType mydecision = null;

                if (response.RESPONSE.CONTENT != null && response.RESPONSE.CONTENT.DECISION != null)
                {
                    mydecision = response.RESPONSE.CONTENT.DECISION;
                }

                r.RequestUID = response.MsgRsHdr.RqUID;
                r.StatusDesc = response.MsgRsHdr.Status.StatusDesc;
                r.StatusCode = response.MsgRsHdr.Status.StatusCode;

                if (mydecision != null)
                {

                    r.decisionCode = mydecision.decision.code;
                    r.decisionDesc = mydecision.decision.Value;

                    if (mydecision.REASONS.Length > 0)
                    {
                        r.decisionReason = mydecision.REASONS[0].Value;
                    }

                    r.decisionTimestamp = mydecision.decisionTimestamp;

                    r.category = this.getDecisionProperty(mydecision.PROPERTIES, "category");

                    r.riskLevel = this.getDecisionProperty(mydecision.PROPERTIES, "riskLevel");
                    r.message = this.getDecisionProperty(mydecision.PROPERTIES, "messageStr");
                    r.firstSeen = this.getDecisionProperty(mydecision.PROPERTIES, "firstSeen");

                    r.firstName1 = this.getDecisionProperty(mydecision.PROPERTIES, "firstName1");
                    r.lastName1 = this.getDecisionProperty(mydecision.PROPERTIES, "lastName1");
                    r.telephone1 = this.getDecisionProperty(mydecision.PROPERTIES, "telephone1");

                    r.firstName2 = this.getDecisionProperty(mydecision.PROPERTIES, "firstName2");
                    r.lastName2 = this.getDecisionProperty(mydecision.PROPERTIES, "lastName2");
                    r.telephone2 = this.getDecisionProperty(mydecision.PROPERTIES, "telephone2");
                    r.positiveTransactions = this.getDecisionProperty(mydecision.PROPERTIES, "positiveTransactions");
                    r.positiveAmount = this.GetDecimalString(this.getDecisionProperty(mydecision.PROPERTIES, "positiveAmount"));
                    r.paidTransactions = this.getDecisionProperty(mydecision.PROPERTIES, "paidTransactions");
                    r.paidAmount = this.GetDecimalString(this.getDecisionProperty(mydecision.PROPERTIES, "paidAmount"));
                    r.negativeTransactions = this.getDecisionProperty(mydecision.PROPERTIES, "negativeTransactions");
                    r.negativeAmount = this.GetDecimalString(this.getDecisionProperty(mydecision.PROPERTIES, "negativeAmount"));
                    r.noOfNegativeTxnsOnLinkedDL = this.getDecisionProperty(mydecision.PROPERTIES, "noOfNegativeTxnsOnLinkedDL");
                    r.dollarNegativeLinkedDL = this.getDecisionProperty(mydecision.PROPERTIES, "dollarNegativeLinkedDL");
                    r.averageDaysToPay = this.getDecisionProperty(mydecision.PROPERTIES, "averageDaysToPay");
                }
            }

            return r;
        }

        /// <summary>
        /// Converts strings like 1.0009E3 to decimal strings
        /// </summary>
        /// <param name="strdec"></param>
        /// <returns></returns>
        private string GetDecimalString(string strdec)
        {
            decimal tempdec = 0;

            try
            {
                tempdec = Decimal.Parse(strdec, System.Globalization.NumberStyles.Float);
            }
            catch
            {
                tempdec = 0;
            }

            return tempdec.ToString();
        }

        private MicroBiltRVD.MBRVDRq_Type MBRequestToObject(MBRequest r)
        {
            // this is a mapping from the fraudxp cost to the microbuilt request type.
            eMBRequestType ert = eMBRequestType.rVd; // default to rVD

            switch (r.FraudXPCostID)
            {
                case eFraudXPCost.Tier1:
                    ert = eMBRequestType.rVd;  // FOR NOW!!!!!!
                    break;

                case eFraudXPCost.Tier2:
                    ert = eMBRequestType.rVd;
                    break;

                case eFraudXPCost.Tier3:
                    ert = eMBRequestType.rVdPlus;
                    break;
            }

            MicroBiltRVD.MBRVDRq_Type test = new MicroBiltRVD.MBRVDRq_Type()
            {
                MsgRqHdr = new MicroBiltRVD.MsgRqHdr_Type()
                {
                    MemberId = this._MemberId,
                    MemberPwd = this._MemberPwd,
                    ReasonCode = "3",
                    RequestType = MicroBiltRVD.MsgRqHdr_TypeRequestType.N,
                    RequestTypeSpecified = true,
                    RefNum = "e12111",
                },
                BankAccount = new MicroBiltRVD.BankAccount_Type[1] {
                     new MicroBiltRVD.BankAccount_Type() {  
                         RoutingNumber = r.RoutingNumber,
                         AccountNum = r.AccountNumber,
                         TypeOfBankAcct = Convert.ToString((int)r.accountType)
                     }
                },
                RuleNum = Convert.ToString((int)ert)
            };

            if (!string.IsNullOrWhiteSpace(r.LicenseNumber) && !string.IsNullOrWhiteSpace(r.LicenseState))
            {

                if (test.PersonInfo == null)
                {
                    test.PersonInfo = new MicroBiltRVD.PersonInfo_Type();
                }

                test.PersonInfo.DriversLicense = new MicroBiltRVD.DriversLicense_Type()
                    {
                        LicenseNum = r.LicenseNumber,
                        StateProv = r.LicenseState
                    };

            }

            if (r.Amount > 0)
            {
                test.CheckAmt = new MicroBiltRVD.CurrencyAmount()
                {
                    Amt = r.Amount
                };
            }

            if (r.CheckNumber > 0)
            {
                test.CheckNum = r.CheckNumber.ToString();
            }

            // add a person
            if (!string.IsNullOrWhiteSpace(r.ContactFirstName) || !string.IsNullOrWhiteSpace(r.ContactLastName))
            {
                if (test.PersonInfo == null)
                {
                    test.PersonInfo = new MicroBiltRVD.PersonInfo_Type();
                }

                test.PersonInfo.PersonName = new MicroBiltRVD.PersonName_Type();

                test.PersonInfo.PersonName.ItemsElementName = new MicroBiltRVD.ItemsChoiceType[] {
                    MicroBiltRVD.ItemsChoiceType.FirstName,
                    MicroBiltRVD.ItemsChoiceType.LastName
                };

                test.PersonInfo.PersonName.Items = new string[] { r.ContactFirstName, r.ContactLastName };
            }

            if (!string.IsNullOrWhiteSpace(r.ContactAddress) ||
                !string.IsNullOrWhiteSpace(r.ContactCity) ||
                !string.IsNullOrWhiteSpace(r.ContactCountry) ||
                !string.IsNullOrWhiteSpace(r.ContactState) ||
                !string.IsNullOrWhiteSpace(r.ContactZip) ||
                !string.IsNullOrWhiteSpace(r.ContactPhoneNumber))
            {
                if (test.PersonInfo == null)
                {
                    test.PersonInfo = new MicroBiltRVD.PersonInfo_Type();
                }

                if (test.PersonInfo.ContactInfo == null)
                {
                    test.PersonInfo.ContactInfo = new MicroBiltRVD.ContactInfo_Type[1];
                }

                test.PersonInfo.ContactInfo[0] = new MicroBiltRVD.ContactInfo_Type
                {
                    PostAddr = new MicroBiltRVD.PostAddr_Type()
                    {
                        City = r.ContactCity,
                        StateProv = r.ContactState,
                        PostalCode = r.ContactZip,
                    },
                    PhoneNum = new MicroBiltRVD.PhoneNum_Type()
                    {
                        Phone = r.ContactPhoneNumber,
                        PhoneType = r.ContactPhoneType ?? "1"
                    },
                };

                if (string.IsNullOrWhiteSpace(r.ContactPhoneNumber))
                {
                    // wipe it out if there is no phone number. it threw an error for us.
                    test.PersonInfo.ContactInfo[0].PhoneNum = null;
                }

                test.PersonInfo.ContactInfo[0].PostAddr.ItemsElementName = new MicroBiltRVD.ItemsChoiceType1[] {
                    MicroBiltRVD.ItemsChoiceType1.Addr1
                };

                test.PersonInfo.ContactInfo[0].PostAddr.Items = new string[] { r.ContactAddress };
            }




            return test;
        }

        private string getDecisionProperty(MicroBiltRVD.ArrayOfPROPERTIESTypePropertyProperty[] list, string p)
        {
            string ret = null;

            MicroBiltRVD.ArrayOfPROPERTIESTypePropertyProperty obj = null;

            if (!string.IsNullOrWhiteSpace(p) && list != null && list.Length > 0)
            {
                obj = list.FirstOrDefault<MicroBiltRVD.ArrayOfPROPERTIESTypePropertyProperty>(a => a.name == p);
            }

            if (obj != null)
            {
                ret = obj.Value;
            }

            return ret;
        }

        private string ToSerialized<T>(T obj)
        {
            System.Xml.Serialization.XmlSerializer x = null;
            StringWriter textWriter = null;
            string ret = null;


            x = new System.Xml.Serialization.XmlSerializer(obj.GetType());
            textWriter = new StringWriter();
            x.Serialize(textWriter, obj);
            ret = textWriter.ToString();

            return ret;
        }




    }
}
