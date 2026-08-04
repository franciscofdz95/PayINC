using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;
using Tsys.Sierra1080.Groups;
using Tsys.Sierra1080.Logging;
using Tsys.Sierra1080.Requests;
using Tsys.TsysUtility;

namespace Tsys.Sierra1080.Response
{

    public  class ParseTASResponse
    {
        public String POSITIVE_BALANCE = "C";
        public String OPEN_TO_BUY = "01";
       
        private ILogging _Logger = new TAS1080Logging();

        public ParseTASResponse(ILogging log)
        {
            this._Logger = log;
        }

        public ParseTASResponse()
        {
 
        }

        public  TASResponse ParseResponse(string AuthResponse)
        {
            if (string.IsNullOrEmpty(AuthResponse))
            {
                throw new TASResponseException("The Response received is empty.", 11000);
            }
            
            AuthResponse = RemoveSTXETX(AuthResponse);
            TASResponse tsysResponse = new TASResponse();
            string Group1Response = null;
            int fsStartIndex = -1;
            int fsEndIndex = -1;

            try
            {
                Dictionary<String, String> responseGroupMap = ParseForResponseGroups(AuthResponse.TrimStart());

                //Parse the group 1 response values.
                Group1Response = responseGroupMap["Group1"];

                Group1Response = validateAndFixGroup1(Group1Response);


                tsysResponse.ReturnedACI = (ReturnedACI)ConvertStrToInt(TsysValidator.MySubString(Group1Response, 3, 4));
                tsysResponse.AuthorizationSourceCode = (AuthSourceCode)ConvertStrToInt(TsysValidator.MySubString(Group1Response, 12, 13));
                tsysResponse.TransactionSequenceNumber = TsysValidator.MySubString(Group1Response, 13, 17);
                tsysResponse.ResponseCode = TsysValidator.MySubString(Group1Response, 17, 19);
                tsysResponse.ApprovalCode = TsysValidator.MySubString(Group1Response, 19, 25).Trim();
                tsysResponse.TransactionDateTime = TsysValidator.MySubString(Group1Response, 25, 37);
                tsysResponse.AVSResultCode = (AVSResultCode)ConvertStrToInt(TsysValidator.MySubString(Group1Response, 53, 54));
                tsysResponse.RetrievalReferenceNumber = TsysValidator.MySubString(Group1Response, 54, 66);

                fsStartIndex = Group1Response.IndexOf(Group1080.FS);
                if (fsStartIndex > -1)
                {
                    fsEndIndex = Group1Response.IndexOf(Group1080.FS, fsStartIndex + 1);
                }

                //Transaction identifier is optional. Generally it is always returned except
                //for auth reversals.
                if (Group1Response.Length > 81)
                {
                    if (fsStartIndex > 0)
                    {
                        //It is more reliable to retrieve this value backwards 15 chars from the 
                        //first FS character.
                        tsysResponse.TransactionIdentifier = TsysValidator.MySubString(Group1Response, fsStartIndex - 15, fsStartIndex);
                    }
                    else
                    {
                        //Usual way. Just substring forward.
                        tsysResponse.TransactionIdentifier = TsysValidator.MySubString(Group1Response, 67, 82);
                    }
                }

                //Validation code might not be present
                if (fsEndIndex > fsStartIndex)
                {
                    tsysResponse.ValidationCode = TsysValidator.MySubString(Group1Response, fsStartIndex + 1, fsEndIndex);
                }

                //AVS response modification
                if (tsysResponse.AVSResultCode.Equals(null))
                {
                    tsysResponse.AVSResultCode = AVSResultCode.NoMatch;
                }

                //CVV response
                string cvvResult = null;
                responseGroupMap.TryGetValue("007", out cvvResult);
                if (string.IsNullOrEmpty(cvvResult))
                {
                    tsysResponse.CVV2ResponseCode = CVV2ResponseCode.NotProcessed;
                }
                else
                {
                    tsysResponse.CVV2ResponseCode = (CVV2ResponseCode)ConvertStrToInt(cvvResult);
                }

                //Additional amounts response
                string settledamount = null;
                responseGroupMap.TryGetValue("022", out settledamount);
                settledamount = getAdditionalAmounts(settledamount);
                tsysResponse.SettledAmount = settledamount;

                //Card level response
                string cardproductcode = null;
                responseGroupMap.TryGetValue("034", out cardproductcode);
                if (!string.IsNullOrEmpty(cardproductcode) && cardproductcode.Length > 1)
                {
                    cardproductcode = TsysValidator.MySubString(cardproductcode, 0, cardproductcode.Length - 1);
                }
                else
                {
                    cardproductcode = "";
                }
                tsysResponse.CardProductCode = cardproductcode;
            }

            catch (TASResponseException Ex)
            {
                throw new TASResponseException("The Response received is empty.", 11000);
            }

            
            return tsysResponse;
        }

        //TO DO: Only for certification
        public TASResponse ParseResponse(string AuthResponse, Request1080 authreq, TransactionCode TransCode)
        {
            AuthResponse = RemoveSTXETX(AuthResponse);
            TASResponse tsysResponse = new TASResponse();

            string Group1Response = null;
            int fsStartIndex = -1;
            int fsEndIndex = -1;

            try
            {
                Dictionary<String, String> responseGroupMap = ParseForResponseGroups(AuthResponse.TrimStart());

                //Parse the group 1 response values.
                Group1Response = responseGroupMap["Group1"];

                Group1Response = validateAndFixGroup1(Group1Response);


                tsysResponse.ReturnedACI = (ReturnedACI)ConvertStrToInt(TsysValidator.MySubString(Group1Response, 3, 4));
                tsysResponse.AuthorizationSourceCode = (AuthSourceCode)ConvertStrToInt(TsysValidator.MySubString(Group1Response, 12, 13));
                tsysResponse.TransactionSequenceNumber = TsysValidator.MySubString(Group1Response, 13, 17);
                tsysResponse.ResponseCode = TsysValidator.MySubString(Group1Response, 17, 19);
                tsysResponse.ApprovalCode = TsysValidator.MySubString(Group1Response, 19, 25).Trim();
                tsysResponse.TransactionDateTime = TsysValidator.MySubString(Group1Response, 25, 37);
                tsysResponse.AVSResultCode = (AVSResultCode)ConvertStrToInt(TsysValidator.MySubString(Group1Response, 53, 54));
                tsysResponse.RetrievalReferenceNumber = TsysValidator.MySubString(Group1Response, 54, 66);

                fsStartIndex = Group1Response.IndexOf(Group1080.FS);
                if (fsStartIndex > -1)
                {
                    fsEndIndex = Group1Response.IndexOf(Group1080.FS, fsStartIndex + 1);
                }

                //Transaction identifier is optional. Generally it is always returned except
                //for auth reversals.
                if (Group1Response.Length > 81)
                {
                    if (fsStartIndex > 0)
                    {
                        //It is more reliable to retrieve this value backwards 15 chars from the 
                        //first FS character.
                        tsysResponse.TransactionIdentifier = TsysValidator.MySubString(Group1Response, fsStartIndex - 15, fsStartIndex);
                    }
                    else
                    {
                        //Usual way. Just substring forward.
                        tsysResponse.TransactionIdentifier = TsysValidator.MySubString(Group1Response, 67, 82);
                    }
                }

                //Validation code might not be present
                if (fsEndIndex > fsStartIndex)
                {
                    tsysResponse.ValidationCode = TsysValidator.MySubString(Group1Response, fsStartIndex + 1, fsEndIndex);
                }

                //AVS response modification
                if (tsysResponse.AVSResultCode.Equals(null))
                {
                    tsysResponse.AVSResultCode = AVSResultCode.NoMatch;
                }

                //CVV response
                string cvvResult = null;
                responseGroupMap.TryGetValue("007", out cvvResult);
                if (string.IsNullOrEmpty(cvvResult))
                {
                    tsysResponse.CVV2ResponseCode = CVV2ResponseCode.NotProcessed;
                }
                else
                {
                    tsysResponse.CVV2ResponseCode = (CVV2ResponseCode)ConvertStrToInt(cvvResult);
                }

                //Additional amounts response
                string settledamount = null;
                responseGroupMap.TryGetValue("022", out settledamount);
                settledamount = getAdditionalAmounts(settledamount);
                tsysResponse.SettledAmount = settledamount;

                //Card level response
                string cardproductcode = null;
                responseGroupMap.TryGetValue("034", out cardproductcode);
                if (!string.IsNullOrEmpty(cardproductcode) && cardproductcode.Length > 1)
                {
                    cardproductcode = TsysValidator.MySubString(cardproductcode, 0, cardproductcode.Length - 1);
                }
                else
                {
                    cardproductcode = "";
                }
                tsysResponse.CardProductCode = cardproductcode;


                //Assign fields from Request.
                tsysResponse.RequestedACI = authreq.AuthorizationGroup.RequestedACI;
                tsysResponse.CardHolderIDCode = authreq.AuthorizationGroup.CardholderIdentificationCode;
                tsysResponse.AccountDataSource = authreq.AuthorizationGroup.AccountDataSourceCode;
                tsysResponse.CardNumber = authreq.AuthorizationGroup.CardNumber;
                tsysResponse.TransCode = TransCode;
                tsysResponse.AuthorizedAmount = authreq.AuthorizationGroup.TransAmount;
                tsysResponse.IsRecurring = authreq.AuthorizationGroup.IsRecurring;
                tsysResponse.IsInstallment = authreq.AuthorizationGroup.IsInstallment;

            }

          
            catch(Exception ex)
            {
                this._Logger.ErrorFormat("An Exception was thrown while Parsing the response: {0}", ex.Message);
                this._Logger.ErrorFormat("Stack Trace: {0}", ex.StackTrace);

                throw new TASResponseException("Failed to Parse the Response.", ex, 11004);

            }

            return tsysResponse;
        }
                
        //Return a Map broken into response groups. The value is the group number
        //and the value is the group response value. GS characters are trimmed but FS
        //characters are maintained.
        private Dictionary<string, string> ParseForResponseGroups(string response)
        {
            Dictionary<String, String> responseMap = new Dictionary<String, String>();
            String groupNum = null;
            String groupVal = null;
            int fsCounter = 0;
            int gsStart = 0;
            int i = 0;

            for (i = 0; i < response.Length; i++)
            {
                char temp = response[i];
                if (fsCounter < 2)
                {
                    if (response[i] == Group1080.FS)
                    {
                        fsCounter++;
                        if (fsCounter >= 2)
                        {
                            //End of Group 1 response.
                            i++;
                            break;
                        }
                    }
                }
            }

            //Group 1 response
            if (i > 88)
            {
                //Unexpected group 1 response length.
                throw new TASResponseException("Invalid Group 1 Response length.",11003);
            }
            groupVal = response.Substring(0, i);
            responseMap.Add("Group1", groupVal);

            //Option group responses
            while ((i + 3) < response.Length)
            {
                groupNum = TsysValidator.MySubString(response, i, i + 3);
                i = i + 3;
                gsStart = i;
                for (; i < response.Length; i++)
                {
                    if ((int)response[i] == Group1080.GS)
                    {
                        break;
                    }
                }
                groupVal = TsysValidator.MySubString(response,gsStart, i);
                i++;
                responseMap.Add(groupNum, groupVal);
            }
            return responseMap;
        }


        private string validateAndFixGroup1(string response)
        {
            String group1Resp = response;
            String value = null;
            int fsIndex = -1;
    
            if(String.IsNullOrEmpty(group1Resp))
            {
              throw new TASResponseException("Group1 Response is Empty",11001);
            }
    
            //Case 1: The txnDateTime is missing a digit from the front or back
            if(response.Length > 36){
                value = TsysValidator.MySubString(response,25, 37);
              if (!TsysValidator.IsNumericOnly(value))
              {
                //Replace with a corrected value.
                group1Resp = TsysValidator.MySubString(response,0, 25);
                group1Resp += DateTime.Now.ToString(Group1080.TXN_DATE_TIME_FORMAT);
                group1Resp += TsysValidator.MySubString(response,36, response.Length);
              }
            }

            //Case 2: Corrupted response. Check for a merged response string.
            //The FS character should be at the 67 or 82 position
            fsIndex = group1Resp.IndexOf(Group1080.FS);
            if(fsIndex != 67 && fsIndex != 82)
            {
                throw new TASResponseException("Malformed Group 1 response received", 11002);
            }

            return group1Resp;  
        }

       //Up to 4 sets of amounts are returned. We will only log the 1st set of
       //amounts if there is anything to log. Return the amount if it is of the 
       //appropriate type.
        private String getAdditionalAmounts(String response)
        {
            if (String.IsNullOrEmpty(response))
            {
                return null;
            }
            String accountType = null;
            String amountType = null;
            String currencyCode = null;
            String sign = null;
            String amount = null;
            int fsStart = 0;
            int fsEnd = 0;

            try
            {
                for (int i = 0; i < response.Length; i++)
                {
                    //Additional amount
                    fsStart = fsEnd;
                    fsEnd = response.IndexOf(Group1080.FS, fsStart + 1);
                    accountType = response.Substring(fsStart, fsEnd);

                    //Additional amount type
                    fsStart = fsEnd;
                    fsStart++;
                    fsEnd = response.IndexOf(Group1080.FS, fsStart);
                    amountType = response.Substring(fsStart, fsEnd);

                    //Additional amount currency code
                    fsStart = fsEnd;
                    fsStart++;
                    fsEnd = response.IndexOf(Group1080.FS, fsStart);
                    currencyCode = response.Substring(fsStart, fsEnd);

                    //Additional amount sign
                    fsStart = fsEnd;
                    fsStart++;
                    fsEnd = response.IndexOf(Group1080.FS, fsStart);
                    sign = response.Substring(fsStart, fsEnd);

                    //Additonal amount
                    fsStart = fsEnd;
                    fsStart++;
                    fsEnd = response.IndexOf(Group1080.FS, fsStart);
                    amount = response.Substring(fsStart, fsEnd);

                    //We are only parsing for the first set of additonal amounts
                    break;
                }
            }

            catch(Exception ex)
            {
                throw new IndexOutOfRangeException();
            }
            
            if (String.IsNullOrEmpty(amount))
            {
                return null;
            }

            if (!POSITIVE_BALANCE.Equals(sign))
            {
                amount = "";
            }

            if (!OPEN_TO_BUY.Equals(amountType))
            {
                amount = "";
            }
                      

            if (!String.IsNullOrEmpty(amount))
            {
                return amount;
            }

            return null;
        }

        private int ConvertStrToInt(string str)
        {
            char ch = Convert.ToChar(str);
            return (int)ch;
        }

        public static string RemoveSTXETX(string inString)
        {
            if (inString == null) return null;
            StringBuilder newString = new StringBuilder();
            char ch;
            for (int i = 0; i < inString.Length; i++)
            {
                ch = inString[i];
                if ((!ch.Equals(Group1080.STX)) && (!ch.Equals(Group1080.ETX)))
                {
                    newString.Append(ch);
                }
            }
            return newString.ToString();
        }

    }
}
