using System;
//using System.Text.RegularExpressions;

namespace PaymentXP.BusinessObjects.FDR
{
    /// <summary>
    /// Summary description for DataElement.
    /// </summary>
    public class DataElement
    {
        public DataElement()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        internal bool bResponse = false;
        internal static bool bValidData;
        public string MessageType;
        private FDRUtil m_FDRutil = new FDRUtil();

        #region "data element name"
        internal static string[] DataElementsName = new string[128]
		{
			"",
			"Extended Bit Map",					//Field #1
			"Primary Account Number",			//Field #2
			"Processing Code",					//Field #3
			"Transaction Amount",				//Field #4
			"",									//Field #5 Settlement Amount, not used ny FDR
			"",									//Field #6 Reserved for future use
			"Transmission Date and Time",		//Field #7  
			"",									//Field #8 Unknown
			"",									//Field #9 Unknown
			"",									//Field #10 Conversion Rate, not used by FDR
			"Systems Trace Audit Number",		//Field #11
			"",									//Field #12 Local Transaction Time, not used by FDR
			"",									//Field #13 Local Transaction Date, not used by FDR
			"Expiration Date",					//Field #14 (YYMM)
			"Settlement Date",					//Field #15 (MMDD)
			"",									//Field #16 Unknown
			"",									//Field #17 Unknown
			"Merchant Type",					//Field #18
			"Acquiring Institution Country Code",//Field #19, ex:0840
			"",									//Field #20 Primary account number, extended, country code, not used by FDR
			"",									//Field #21 Forwarding Institution Country Code, not used by FDR
			"Point Of Service Entry Mode",		//Field #22
            "",				                    //Field #23 				 
			"",									//Field #24 Unknown
			"Point of service",					//Field #25 
			"",									//Field #26 Point of service PIN capture code, not used by FDR
			"","","","","",						//Field #27 to #31 Unknown			 
			"",									//Field #32 Acquiring Institution Identification Code, not used by FDR
			"",									//Field #33 Forwarding institution identification code, not used by FDR
			"",									//Field #34 primary account number extended, not used by FDR
			"Track 2 Data",						//Field #35
			"",									//Field #36 Unknown
			"Retrieval Reference Number",		//Field #37
			"Authorization Identification Response",//Field #38				 
			"Response Code",					//Field #39					 
			"",									//Field #40 Service Restriction Code, not used by FDR
			"Card Acceptor Terminal Identification",//Field #41
			"Card Acceptor Identification Code",//Field #42
			"Card Acceptor Name and Location",	//Field #43
			"Additional Response Data",			//Field #44					 
			"Track 1 Data",						//Field #45
			"","",								//Field #46, 47 Unknown			 
			"Additional Data - Private",		//Field #48			 
			"",									//Field #49 Transaction Currency Code, not used by FDR
			"",									//Field #50 Settlement Currency Code, not used by FDR
			"",									//Field #51 Cardholder billing, not used by FDR
			"PIN Data",							//Field #52
			"Security related control information for PINs",//Field #53
			"Additional Amounts",				//Field #54
			"Chip Data",						//Field #55
			"","","",							//Field #56, 57, 58 Unknown  
			"",									//Field #59 National Point-Of-Service Geographic Data, not used by FDR
			"Reserved for private use",			//Field #60				 
			"Cash Back Amount for VISA",		//Field #61
			"Custom Payment Service Field",		//Field #62 
			"",									//Field #63 Unknown
			"",									//Field #64 Message authentication field, not used by FDR
			"","","",							//Field #65, 66, 67 Unknown		 
			"",									//Field #68 Receiving institution code, not used by FDR
			"",									//Field #69 Unknown
			"Network Managment Information Code",//Field #70
			"","",								//Field #71, 72 Unknown		 
			"",									//Field #73 Action Data, not used by FDR
			"","","","","","","","","","","","","","","","", //Field #74 to #89 Unknown			 
			"Original Data Element",	        //Field #90 
			"","","","",						//Field #91 to #94 Unknown	
			"Replacement amounts", 				//Field #95
			"","","","","","",					//Field #96 to #101 Unknown	
			"Account #1",						//Field #102
			"Account #2",						//Field #103, not used by FDR
			"","",								//Field #104, 105 Unknown	
			"Loyalty Data",						//Field #106
			"Additional Loyalty Data 1",		//Field #107
			"Additional Loyalty Data 2",		//Field #108
			"Additional Loyalty Data 3",		//Field #109
			"","","","","","","","","","",		//Field #110 to #119 Unknown		
			"Third Party Processor Data",		//Field #120
			"","",								//Field #121, 122 Unknown
			"Address Verification Service(AVS)",//Field #123
			"",									//Field #124
			"Supporting Information",			//Field #125
			"CVV2/CVC2/CID/CSC Data",			//Field #126
			"Non-mon update information"		//Field #127
		};
        #endregion

        #region "bitNum"
        public enum BitNum
        {
            SecondaryBitMap = 1,
            PrimaryAccountNum = 2,
            ProcessingCode = 3,
            TransactionAmt = 4,
            UnknownBit5 = 5,
            UnknownBit6 = 6,
            TransmissionDateNTime = 7,
            UnknownBit8 = 8,
            UnknownBit9 = 9,
            UnknownBit10 = 10,
            SystemsTraceAuditNum = 11,
            UnknownBit12 = 12,
            UnknownBit13 = 13,
            ExpirationDate = 14,
            SettlementDate = 15, 
            UnknownBit16 = 16,
            UnknownBit17 = 17,
            MerchantType = 18,
            AcquiringICCode = 19,
            UnknownBit20 = 20,
            UnknownBit21 = 21,
            POSEntryMode = 22,
            UnknownBit23 = 21, 
            UnknownBit24 = 24,
            POSConditionCode = 25,
            UnknownBit26 = 26,
            UnknownBit27 = 27,
            UnknownBit28 = 28,
            UnknownBit29 = 29,
            UnknownBit30 = 30,
            UnknownBit31 = 31,
            UnknownBit32 = 32,
            UnknownBit33 = 33,
            UnknownBit34 = 34,
            Track2Data = 35,
            UnknownBit36 = 36,
            RetrievalRefNum = 37,
            AuthCode = 38,
            ResponseCode = 39,
            UnknownBit40 = 40,
            CardAcceptorTerminalID = 41,
            CardAcceptorIDCode = 42,
            CardAcceptorNameNLoc = 43,
            AdditionalResponseData = 44,
            Track1Data = 45,
            UnknownBit46 = 46,
            UnknownBit47 = 47,
            AdditionalPrivateData = 48,
            UnknownBit49 = 49,
            UnknownBit50 = 50,
            UnknownBit51 = 51,
            PINData = 52,
            UnknownBit53 = 53, 
            AdditionalAmt = 54,
            UnknownBit55 = 55,
            UnknownBit56 = 56,
            UnknownBit57 = 57,
            UnknownBit58 = 58,
            UnknownBit59 = 59,
            UnknownBit60 = 60,
            UnknownBit61 = 61,
            CustomPaymentService = 62,
            UnknownBit63 = 63,
            UnknownBit64 = 64,
            UnknownBit65 = 65,
            UnknownBit66 = 66,
            UnknownBit67 = 67,
            UnknownBit68 = 68,
            UnknownBit69 = 69,
            NetworkManagementInfoCode = 70,
            UnknownBit71 = 71,
            UnknownBit72 = 72,
            UnknownBit73 = 73,
            UnknownBit74 = 74,
            UnknownBit75 = 75,
            UnknownBit76 = 76,
            UnknownBit77 = 77,
            UnknownBit78 = 78,
            UnknownBit79 = 79,
            UnknownBit80 = 80,
            UnknownBit81 = 81,
            UnknownBit82 = 82,
            UnknownBit83 = 83,
            UnknownBit84 = 84,
            UnknownBit85 = 85,
            UnknownBit86 = 86,
            UnknownBit87 = 87,
            UnknownBit88 = 88,
            UnknownBit89 = 89,
            OriginalDataElement = 90, 
            UnknownBit91 = 91,
            UnknownBit92 = 92,
            UnknownBit93 = 93,
            UnknownBit94 = 94,
            UnknownBit95 = 95,
            UnknownBit96 = 96,
            UnknownBit97 = 97,
            UnknownBit98 = 98,
            UnknownBit99 = 99,
            UnknownBit100 = 100,
            UnknownBit101 = 101,
            AccountInfo1 = 102,
            UnknownBit103 = 103,
            UnknownBit104 = 104,
            UnknownBit105 = 105,
            LoyaltyData = 106,
            AdditionalLoyaltyData1 = 107,
            AdditionalLoyaltyData2 = 108,
            AdditionalLoyaltyData3 = 109,
            UnknownBit110 = 110,
            UnknownBit111 = 111,
            UnknownBit112 = 112,
            UnknownBit113 = 113,
            UnknownBit114 = 114,
            UnknownBit115 = 115,
            UnknownBit116 = 116,
            UnknownBit117 = 117,
            UnknownBit118 = 118,
            UnknownBit119 = 119,
            UnknownBit120 = 120, 
            UnknownBit121 = 121,
            UnknownBit122 = 122,
            AVSCheckAuthData = 123,
            UnknownBit124 = 124,
            SupportingInformation = 125,
            IssuerTraceData = 126, 
            AcquirerTraceData = 127,
            UnknownBit128 = 128,
        }
        #endregion

        #region "VarDataElement"
        public struct VarDataElement
        {
            public string Name;
            public string Size;
        }
        #endregion

        #region "enum Format"
        public enum Format		//Store the actual size of variable Data Elements
        {
            LLVAR = 2,
            LLLVAR = 3
        }
        #endregion

        #region "enum DESize"
        public enum DESize				//Data Elements Size
        {
            //SecondaryBitMap			= 64,	//SecondaryBitMap indicates last 8 byte data bits are set...
            PrimaryAccountNum = 19,	        //Field #2  
            ProcessingCode = 6,	            //Field #3
            Amount = 12,	                //Field #4
            TransmissionDateNTime = 10,	    //Field #7 MMDDhhmmss
            SystemsTraceAuditNum = 6,	    //Field #11 		 
            ExpirationDate = 4,	            //Field #14 YYMM
            SettlementDate = 4,	            //Field #15 MMDD
            MerchantType = 4,	            //Field #18
            AcquiringICCode = 4,	        //Field #19
            POSEntryMode = 4,	            //Field #22           
            POSConditionCode = 2,	        //Field #25			 
            Track2Data = 37,	            //Field #35
            RetrievalRefNum = 12,	        //Field #37
            AuthCode = 6,	                //Field #38
            ResponseCode = 2,	            //Field #39			 
            CardAcceptorTerminalID = 8,	    //Field #41
            CardAcceptorIDCode = 16,	    //Field #42
            CardAcceptorNameNLoc = 40,	    //Field #43
            AdditionalResponseData = 30,	//Field #44
            Track1Data = 76,	            //Field #45
            AdditionalPrivateData = 255,	//Field #48			 
            PINData = 8,	                //Field #52			
            SecurityForPIN = 16,	        //Field #53
            AdditionalAmt = 120,	        //Field #54
            ChipData = 254,	                //Field #55
            ReservedForPrivate = 29,	    //Field #60				 
            CashBackAmt = 12,	            //Field #61
            CustomPaymentService = 25,	    //Field #62 		 
            NetworkManagementInfoCode = 3,	//Field #70 			 
            OriginalDataElement = 42,	    //Field #90 
            ReplacementAmt = 42,	        //Field #95 ?
            AccountInfo1 = 28,              //Field #102 ? 
            LoyaltyData = 255,	            //Field #106 ?
            AdditionLoyaltyData1 = 255,	    //Field #107 ?
            AdditionLoyaltyData2 = 255,	    //Field #108 ?
            AdditionLoyaltyData3 = 255,	    //Field #109 ?
            ThirdPartyProcessorData = 34,	//Field #120 ?
            AVSCheckAuthData = 29,	        //Field #123	
            SupportingInformation = 255,	//Field #125 ?
            IssuerTraceData = 5,	        //Field #126 ?
            AcquirerTraceData = 200	        //Field #127 ?
        }
        #endregion

        #region "Data element"
        protected string m_AcquiringICCode;// Field #19       
        protected string m_AuthorizationIdentificationResponse; // Field #39
        protected string m_CardAcceptorTerminalIdentification;
        protected string m_CardAcceptorIdentificationCode;
        protected string m_CardAcceptorNameNLoc;
        protected string m_ExpirationDate;
        protected string m_InitialMessageType;
        protected string m_LocalTransactionTime;
        protected string m_LocalTransactionDate;
        protected string m_MerchantType;
        protected string m_MessageSecurityCode;			
        protected string m_NetworkManagementInfoCode;
        protected string m_OriginalDataElement;		
        protected string m_PINData;
        protected string m_POSEntryMode;
        protected string m_POSConditionCode;
        protected string m_ProcessingCode;       
        protected string m_ResponseCode;						
        protected string m_RetrievalRefNum;       
        protected string m_SystemsTraceAuditNum;
        protected string m_TransactionAmt;      
        protected string m_TransactionCurrencyCode;
        protected string m_TransmissionDateNTime;
        protected string m_SettlementDate;
        	 
        protected DateTime m_TransmissionDateandTime;
        protected DateTime m_LocalTransactionDateTime;

        protected VarDataElement m_Var_AccountInfo1;
        protected VarDataElement m_Var_AcquiringIICode;
        protected VarDataElement m_Var_AcquirerTransportData;
        protected VarDataElement m_Var_AcquirerTraceData;
        protected VarDataElement m_Var_AdditionalAmts;
        protected VarDataElement m_Var_AdditionalResponseData;
        protected VarDataElement m_Var_AdditionalPrivateData;
        protected VarDataElement m_Var_AdviceReversalReasonCode; 
        protected VarDataElement m_Var_AVSCheckAuthData;
        protected VarDataElement m_Var_CustomPaymentService;
        protected VarDataElement m_Var_UnknownBit060;      
        protected VarDataElement m_Var_IssuerTraceData;
        protected VarDataElement m_Var_LoyaltyData;
        protected VarDataElement m_Var_AdditionalLoyaltyData1;
        protected VarDataElement m_Var_AdditionalLoyaltyData2;
        protected VarDataElement m_Var_AdditionalLoyaltyData3; 
        protected VarDataElement m_Var_NationalPOSConditionCode;
        protected VarDataElement m_Var_NationalPOSGeographicData;
        protected VarDataElement m_Var_NetworkManagementInfo;
        protected VarDataElement m_Var_PrimaryAccountNum;      
        protected VarDataElement m_Var_SupportingInformation;
        protected VarDataElement m_Var_Track1Data;
        protected VarDataElement m_Var_Track2Data;
        #endregion

        #region "data element get/set"
        public string AcquiringICCode           
        {
            get { return (m_AcquiringICCode); }
            set
            {
                m_AcquiringICCode = value;
                if (!bResponse)
                    m_FDRutil.ValidateNumericField(m_AcquiringICCode, (int)DESize.AcquiringICCode, BitNum.AcquiringICCode);
            }
        }
      
        public string AVSCheckAuthDataStrVal    
        {
            get { return (AVSCheckAuthData.Name); }
            set { AVSCheckAuthData = SetVarDataElement(value, ""); }
        }

        public string CustomPaymentServiceStrVal
        {
            get { return (CustomPaymentService.Name); }
            set { CustomPaymentService = SetVarDataElement(value, ""); }
        }

        public string AuthCode					
        {
            get { return (m_AuthorizationIdentificationResponse); }
            set
            {
                m_AuthorizationIdentificationResponse = value;
                if (!bResponse)
                    m_FDRutil.ValidateAlphaNumericField(m_AuthorizationIdentificationResponse, (int)DESize.AuthCode, BitNum.AuthCode);
            }
        }

        public string CardAcceptorTerminalID    
        {
            get { return (m_CardAcceptorTerminalIdentification); }
            set
            {
                m_CardAcceptorTerminalIdentification = value;
                if (!bResponse)
                    m_FDRutil.ValidateAlphaNumericField(m_CardAcceptorTerminalIdentification, (int)DESize.CardAcceptorTerminalID, BitNum.CardAcceptorTerminalID);
            }
        }

        public string CardAcceptorIDCode        
        {
            get { return (m_CardAcceptorIdentificationCode); }
            set
            {
                m_CardAcceptorIdentificationCode = value;
                if (!bResponse)
                    m_FDRutil.ValidateAlphaNumericField(m_CardAcceptorIdentificationCode, (int)DESize.CardAcceptorIDCode, BitNum.CardAcceptorIDCode);
            }
        }

        public string CardAcceptorNameNLoc      
        {
            get { return (m_CardAcceptorNameNLoc); }
            set
            {
                m_CardAcceptorNameNLoc = value;
                if (!bResponse)
                    m_FDRutil.ValidateAlphaNumericField(m_CardAcceptorNameNLoc, (int)DESize.CardAcceptorNameNLoc, BitNum.CardAcceptorNameNLoc);
            }
        }
       
        public string ExpirationDate            
        {
            get { return (m_ExpirationDate); }
            set
            {
                m_ExpirationDate = value;

                bool isvalid = false;

                if (m_FDRutil.IsNumericTest(m_ExpirationDate) && m_FDRutil.IsValidLength(m_ExpirationDate, (int)DESize.ExpirationDate))
                    isvalid = true;
                else
                    FDRLogger.LogInputDatatError(BitNum.ExpirationDate, m_ExpirationDate, FDRConstant.errField);

                //if (m_FDRutil.IsValidLength(m_ExpirationDate, (int)DESize.ExpirationDate))
                //    isvalid = true;
                //else
                //    FDRLogger.LogInputDatatError(BitNum.ExpirationDate, m_ExpirationDate, FDRConstant.errField);

                if (bValidData)		//If bValidData is already false, maintain its state
                    bValidData = isvalid;

                //if (!bResponse)
                //    m_FDRutil.ValidateNumericField(m_ExpirationDate, (int)DESize.ExpirationDate, BitNum.ExpirationDate);
            }
        }   

        public string InitialMessageType        
        {
            get { return (m_InitialMessageType); }
            set { m_InitialMessageType = value; }
        }

        public string IssuerTraceDataStrVal     
        {
            get { return IssuerTraceData.Name; }
            set { IssuerTraceData = SetVarDataElement(value, ""); }
        }      

        public string MerchantType              
        {
            get { return (m_MerchantType); }
            set
            {
                m_MerchantType = value;
                if (!bResponse)
                    m_FDRutil.ValidateNumericField(m_MerchantType, (int)DESize.MerchantType, BitNum.MerchantType);
            }
        }      

        public string NetworkManagementInfoCode	
        {
            get { return (m_NetworkManagementInfoCode); }
            set
            {
                m_NetworkManagementInfoCode = value;
                if (!bResponse)
                    m_FDRutil.ValidateNumericField(m_NetworkManagementInfoCode, (int)DESize.NetworkManagementInfoCode, BitNum.NetworkManagementInfoCode);
            }
        }

        public string OriginalDataElement				 
        {
            get { return (m_OriginalDataElement); }
            set
            {
                m_OriginalDataElement = value;
                if (!bResponse)
                    m_FDRutil.ValidateNumericField(m_OriginalDataElement, (int)DESize.OriginalDataElement, BitNum.OriginalDataElement);
            }
        }

        public string POSEntryMode              
        {
            get { return (m_POSEntryMode); }
            set
            {
                m_POSEntryMode = value;
                if (!bResponse)
                    m_FDRutil.ValidateNumericField(m_POSEntryMode, (int)DESize.POSEntryMode, BitNum.POSEntryMode);
            }
        }

        public string POSConditionCode          
        {
            get { return (m_POSConditionCode); }
            set
            {
                m_POSConditionCode = value;
                if (!bResponse)
                    m_FDRutil.ValidateNumericField(m_POSConditionCode, (int)DESize.POSConditionCode, BitNum.POSConditionCode);
            }
        }

        public string PrimaryAccountNumStrVal   
        {
            get { return (PrimaryAccountNum.Name); }
            set { PrimaryAccountNum = SetVarDataElement(value, ""); }
        }

        public string ProcessingCode            
        {
            get { return (m_ProcessingCode); }
            set
            {
                m_ProcessingCode = value;
                if (!bResponse)
                    m_FDRutil.ValidateNumericField(m_ProcessingCode, (int)DESize.ProcessingCode, BitNum.ProcessingCode);
            }
        }       

        public string ResponseCode              
        {
            get { return (m_ResponseCode); }
            set
            {
                m_ResponseCode = value;
                if (!bResponse)
                    m_FDRutil.ValidateAlphaNumericField(m_ResponseCode, (int)DESize.ResponseCode, BitNum.ResponseCode);
            }
        }

        public string RetrievalRefNum           
        {
            get { return (m_RetrievalRefNum); }
            set
            {
                m_RetrievalRefNum = value;
                if (!bResponse)
                    m_FDRutil.ValidateAlphaNumericField(m_RetrievalRefNum, (int)DESize.RetrievalRefNum, BitNum.RetrievalRefNum);
            }
        }     

        public string SystemsTraceAuditNum      
        {
            get { return (m_SystemsTraceAuditNum); }
            set
            {
                m_SystemsTraceAuditNum = value;
                if (!bResponse)
                    m_FDRutil.ValidateNumericField(m_SystemsTraceAuditNum, (int)DESize.SystemsTraceAuditNum, BitNum.SystemsTraceAuditNum);
            }
        }        

        public string TransactionAmt            
        {
            get { return (m_TransactionAmt); }
            set
            {
                m_TransactionAmt = value;
                if (!bResponse)
                    m_FDRutil.ValidateNumericField(m_TransactionAmt, (int)DESize.Amount, BitNum.TransactionAmt);
            }
        }

        public string TransmissionDateNTime     
        {
            get { return (m_TransmissionDateNTime); }
            set
            {
                m_TransmissionDateNTime = value;
                if (!bResponse)
                    m_FDRutil.ValidateNumericField(m_TransmissionDateNTime, (int)DESize.TransmissionDateNTime, BitNum.TransmissionDateNTime);
            }
        }

        public string Track1DataStrVal          
        {
            get { return (Track1Data.Name); }
            set { Track1Data = SetVarDataElement(value, ""); }
        }

        public string Track2DataStrVal          
        {
            get { return (Track2Data.Name); }
            set { Track2Data = SetVarDataElement(value, ""); }
        }        

        public DateTime TransmissionDateAndTime 
        {
            get { return m_TransmissionDateandTime; }
            set
            {
                m_TransmissionDateandTime = value;
                TransmissionDateNTime = m_TransmissionDateandTime.ToString("MMddhhmmss");		//Format MMDDhhmmss
            }
        }        

        public VarDataElement AccountInfo1		
        {
            get { return (m_Var_AccountInfo1); }
            set
            {
                m_Var_AccountInfo1 = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateAlphaNumericVARField(m_Var_AccountInfo1.Name, (int)DESize.AccountInfo1, BitNum.AccountInfo1);
                    if (bValidData)
                        m_Var_AccountInfo1.Size = SetLLL_VarDataSize(m_Var_AccountInfo1.Name);
                }
            }
        }

        public VarDataElement AdditionalResponseData	
        {
            get { return (m_Var_AdditionalResponseData); }
            set 
            {  
                m_Var_AdditionalResponseData = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateAlphaNumericVARField(m_Var_AdditionalResponseData.Name, (int)DESize.AdditionalResponseData, BitNum.AdditionalResponseData);
                    if (bValidData)
                        m_Var_AdditionalResponseData.Size = SetLL_VarDataSize(m_Var_AdditionalResponseData.Name);
                }
            }
        }        

        public VarDataElement AdditionalPrivateData	
        {
            get { return (m_Var_AdditionalPrivateData); }
            set 
            {  
                m_Var_AdditionalPrivateData = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateNumericField(m_Var_AdditionalPrivateData.Name, (int)DESize.AdditionalPrivateData, BitNum.AdditionalPrivateData);
                    if (bValidData)
                        m_Var_AdditionalPrivateData.Size = SetLLL_VarDataSize(m_Var_AdditionalPrivateData.Name);
                }
            }
        } 
       
        public VarDataElement AcquirerTraceData		
        {
            get { return (m_Var_AcquirerTraceData); }
            set
            {
                m_Var_AcquirerTraceData = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateAlphaNumericVARField(m_Var_AcquirerTraceData.Name, (int)DESize.AcquirerTraceData, BitNum.AcquirerTraceData);
                    if (bValidData)
                        m_Var_AcquirerTraceData.Size = SetLLL_VarDataSize(m_Var_AcquirerTraceData.Name);
                }
            }
        }        

        //public void SetAVSCheckAuthData(string address, string zip)
        //{
        //    bool isValid = true;                

        //    if (!string.IsNullOrEmpty(zip) || !string.IsNullOrEmpty(address))
        //    {
                
        //        //if (m_FDRutil.IsNumericTest(zip))
        //        if (m_FDRutil.IsAlphaNumericNoPeriodWithSpaceTest(zip))
        //        {
        //            zip = zip.PadRight(9, ' ');                        
        //        }
        //        else
        //        {
        //            isValid = false;
        //        }

        //        if(isValid)
        //        {
        //            if (address.Length > 20)
        //                address = address.Substring(0, 20);

        //            if (!m_FDRutil.IsAlphaNumericPeriodSpaceTest(address))
        //                isValid = false;                            
        //        }
        //    }

        //    string value = zip + address;

        //    if (isValid)
        //    {
        //        VarDataElement element = new VarDataElement();
        //        element.Name = value;

        //        AVSCheckAuthData = element;
        //    }
        //    else
        //    {
        //        FDRLogger.LogInputDatatError(BitNum.AVSCheckAuthData, value, FDRConstant.errField);  
        //    }

        //    if (bValidData)		//If bValidData is already false, maintain its state
        //        bValidData = isValid;
        //}

        //public void SetAVSCheckAuthData(string address, string zip)
        //{
        //    bool isValid = true;

        //    if (!string.IsNullOrEmpty(zip) || !string.IsNullOrEmpty(address))
        //    {

        //        //if (m_FDRutil.IsNumericTest(zip))
        //        if (m_FDRutil.IsAlphaNumericNoPeriodWithSpaceTest(zip))
        //        {
        //            zip = zip.PadRight(9, ' ');
        //        }
        //        else
        //        {
        //            isValid = false;
        //        }

        //        if (isValid)
        //        {
        //            if (address.Length > 20)
        //                address = address.Substring(0, 20);

        //            if (!m_FDRutil.IsAlphaNumericPeriodSpaceTest(address))
        //                isValid = false;
        //        }
        //    }

        //    string value = zip + address;

        //    if (isValid)
        //    {
        //        VarDataElement element = new VarDataElement();
        //        element.Name = value;

        //        AVSCheckAuthData = element;
        //    }
        //    else
        //    {
        //        FDRLogger.LogInputDatatError(BitNum.AVSCheckAuthData, value, FDRConstant.errField);
        //    }

        //    if (bValidData)		//If bValidData is already false, maintain its state
        //        bValidData = isValid;
        //}

        public void SetAVSCheckAuthData(string address, string zip)
        {
            bool isValid = true;

            string addressCopy = string.Empty;
            string zipCopy = string.Empty;

            if (!string.IsNullOrEmpty(zip))
            {
                zipCopy = zip.Length > 9 ? zip.Substring(0, 9) : zip.PadRight(9, ' ');
                isValid = m_FDRutil.IsAlphaNumericNoPeriodWithSpaceTest(zip); // validate raw zip
            }

            if (isValid)
            {
                if (!string.IsNullOrEmpty(address))
                {
                    addressCopy = address.Length > 20 ? address.Substring(0, 20) : address;

                    if (string.IsNullOrEmpty(zip))
                        zipCopy = zip.PadRight(9, ' ');

                    isValid = m_FDRutil.IsAlphaNumericPeriodSpaceTest(address); // validate raw address
                }
            }

            if (isValid)
            {
                //string element = zipCopy + addressCopy;
                VarDataElement element = new VarDataElement();
                element.Name = zipCopy + addressCopy;
                AVSCheckAuthData = element;
            }
            else
            {
                FDRLogger.LogInputDatatError(BitNum.AVSCheckAuthData, ("[" + address + "][" + zip + "]"), FDRConstant.errField);
            }

            if (bValidData) //If bValidData is already false, maintain its state
                bValidData = isValid;
        }

        public VarDataElement AVSCheckAuthData		
        {
            get { return (m_Var_AVSCheckAuthData); }
            internal set
            {
                m_Var_AVSCheckAuthData = value;
                if (!bResponse)
                {
                    //m_FDRutil.ValidateAlphaNumericVARField(m_Var_AVSCheckAuthData.Name, (int)DESize.AVSCheckAuthData, BitNum.AVSCheckAuthData);
                    if (bValidData)
                        m_Var_AVSCheckAuthData.Size = SetLL_VarDataSize(m_Var_AVSCheckAuthData.Name);
                }
            }
            //set
            //{
            //    m_Var_AVSCheckAuthData = value;
            //    if (!bResponse)
            //    {
            //        m_FDRutil.ValidateAlphaNumericVARField(m_Var_AVSCheckAuthData.Name, (int)DESize.AVSCheckAuthData, BitNum.AVSCheckAuthData);
            //        if (bValidData)
            //            m_Var_AVSCheckAuthData.Size = SetLL_VarDataSize(m_Var_AVSCheckAuthData.Name);
            //    }
            //}
        }

        public VarDataElement CustomPaymentService	
        {
            get { return (m_Var_CustomPaymentService); }
            set 
            {
                m_Var_CustomPaymentService = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateAlphaNumericVARField(m_Var_CustomPaymentService.Name, (int)DESize.CustomPaymentService, BitNum.CustomPaymentService);
                    if (bValidData)
                        m_Var_CustomPaymentService.Size = SetLL_VarDataSize(m_Var_CustomPaymentService.Name);
                }
            }
        }

        public string UnknownBit060StrVal
        {
            get { return (UnknownBit060.Name); }
            set { UnknownBit060 = SetVarDataElement(value, ""); }
        }

        public VarDataElement UnknownBit060
        {
            get { return (this.m_Var_UnknownBit060); }
            set
            {
                m_Var_UnknownBit060 = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateNumericWithSpaceVARField(m_Var_UnknownBit060.Name, (int)DESize.ReservedForPrivate, BitNum.UnknownBit60);
                    if (bValidData)
                        m_Var_UnknownBit060.Size = SetLL_VarDataSize(m_Var_UnknownBit060.Name);
                }
            }
        }

        public VarDataElement InitalizeVarDEStruct()
        {
            VarDataElement vDataElement;
            vDataElement.Name = "";
            vDataElement.Size = "";
            return vDataElement;
        }

        public VarDataElement IssuerTraceData		
        {
            get { return (m_Var_IssuerTraceData); }
            set
            {
                m_Var_IssuerTraceData = value;
                if (!bResponse)
                {
                    //m_FDRutil.ValidateAlphaNumericVARField(m_Var_IssuerTraceData.Name, (int)DESize.IssuerTraceData, BitNum.IssuerTraceData);
                    //if (bValidData)
                    //    m_Var_IssuerTraceData.Size = SetLL_VarDataSize(m_Var_IssuerTraceData.Name);

                    bool isvalid = false;

                    if (m_FDRutil.IsNumericTest(m_Var_IssuerTraceData.Name) && m_FDRutil.IsValidVARLength(m_Var_IssuerTraceData.Name, (int)DESize.IssuerTraceData))
                        isvalid = true;
                    else
                        FDRLogger.LogInputDatatError(BitNum.IssuerTraceData, m_Var_IssuerTraceData.Name, FDRConstant.errField);

                    if (bValidData)		//If bValidData is already false, maintain its state
                        bValidData = isvalid;

                    // m_FDRutil.ValidateVARField(m_Var_PrimaryAccountNum.Name, (int)DESize.PrimaryAccountNum, BitNum.PrimaryAccountNum);
                    if (bValidData)
                        m_Var_IssuerTraceData.Size = SetLL_VarDataSize(m_Var_IssuerTraceData.Name);
                }
            }
        }        

        public VarDataElement NetworkManagementInfo	
        {
            get { return (m_Var_NetworkManagementInfo); }
            set { m_Var_NetworkManagementInfo = value; }
        }

        public VarDataElement PrimaryAccountNum		
        {
            get { return (m_Var_PrimaryAccountNum); }
            set
            {
                m_Var_PrimaryAccountNum = value;                

                if (!bResponse)
                {
                    bool isvalid = false;

                    if (m_FDRutil.IsNumericTest(m_Var_PrimaryAccountNum.Name) && m_FDRutil.IsValidVARLength(m_Var_PrimaryAccountNum.Name, (int)DESize.PrimaryAccountNum))                    
                        isvalid = true;                    
                    else
                        FDRLogger.LogInputDatatError(BitNum.PrimaryAccountNum, m_Var_PrimaryAccountNum.Name, FDRConstant.errField);                                            

                    if (bValidData)		//If bValidData is already false, maintain its state
                        bValidData = isvalid;

                    // m_FDRutil.ValidateVARField(m_Var_PrimaryAccountNum.Name, (int)DESize.PrimaryAccountNum, BitNum.PrimaryAccountNum);
                    if (bValidData)
                        m_Var_PrimaryAccountNum.Size = SetLL_VarDataSize(m_Var_PrimaryAccountNum.Name);
                }
            }
        }    

        public VarDataElement SetVarDataElement(string strVal, string size)
        {
            VarDataElement varDEObj;
            varDEObj.Name = strVal;
            varDEObj.Size = size;
            return varDEObj;
        }

        public VarDataElement SupportingInformation
        {
            get { return (m_Var_SupportingInformation); }
            set { m_Var_SupportingInformation = value; }
        }

        public VarDataElement Track1Data			
        {
            get { return (m_Var_Track1Data); }
            set
            {
                m_Var_Track1Data = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateAlphaNumericVARField(m_Var_Track1Data.Name, (int)DESize.Track1Data, BitNum.Track1Data);
                    if (bValidData)
                        m_Var_Track1Data.Size = SetLL_VarDataSize(m_Var_Track1Data.Name);
                }
            }
        }

        public VarDataElement Track2Data			
        {
            get { return (m_Var_Track2Data); }
            set
            {
                m_Var_Track2Data = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateAlphaNumericVARField(m_Var_Track2Data.Name, (int)DESize.Track2Data, BitNum.Track2Data);
                    if (bValidData)
                        m_Var_Track2Data.Size = SetLL_VarDataSize(m_Var_Track2Data.Name);
                }
            }
        }

        public VarDataElement LoyaltyData
        {
            get { return (m_Var_LoyaltyData); }
            set
            {
                m_Var_LoyaltyData = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateVARField(m_Var_LoyaltyData.Name, (int)DESize.LoyaltyData, BitNum.LoyaltyData);
                    if (bValidData)
                        m_Var_LoyaltyData.Size = SetLL_VarDataSize(m_Var_LoyaltyData.Name);
                }
            }
        }

        public VarDataElement AdditionalLoyaltyData1
        {
            get { return (m_Var_AdditionalLoyaltyData1); }
            set
            {
                m_Var_AdditionalLoyaltyData1 = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateVARField(m_Var_AdditionalLoyaltyData1.Name, (int)DESize.AdditionLoyaltyData1, BitNum.AdditionalLoyaltyData1);
                    if (bValidData)
                        m_Var_AdditionalLoyaltyData1.Size = SetLL_VarDataSize(m_Var_AdditionalLoyaltyData1.Name);
                }
            }
        }

        public VarDataElement AdditionalLoyaltyData2
        {
            get { return (m_Var_AdditionalLoyaltyData2); }
            set
            {
                m_Var_AdditionalLoyaltyData2 = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateVARField(m_Var_AdditionalLoyaltyData2.Name, (int)DESize.AdditionLoyaltyData2, BitNum.AdditionalLoyaltyData2);
                    if (bValidData)
                        m_Var_AdditionalLoyaltyData2.Size = SetLL_VarDataSize(m_Var_AdditionalLoyaltyData2.Name);
                }
            }
        }

        public VarDataElement AdditionalLoyaltyData3
        {
            get { return (m_Var_AdditionalLoyaltyData3); }
            set
            {
                m_Var_AdditionalLoyaltyData3 = value;
                if (!bResponse)
                {
                    m_FDRutil.ValidateVARField(m_Var_AdditionalLoyaltyData3.Name, (int)DESize.AdditionLoyaltyData3, BitNum.AdditionalLoyaltyData3);
                    if (bValidData)
                        m_Var_AdditionalLoyaltyData3.Size = SetLL_VarDataSize(m_Var_AdditionalLoyaltyData3.Name);
                }
            }
        }       

        #endregion

        #region "string SetLL_VarDataSizes"
        public string SetLL_VarDataSize(string strVal)
        {
            return (String.Format("{0," + (int)Format.LLVAR + ":00}", strVal.Length));
        }
        #endregion

        #region "string SetLLL_VarDataSizes"
        public string SetLLL_VarDataSize(string strVal)
        {
            return (String.Format("{0," + (int)Format.LLLVAR + ":000}", strVal.Length));
        }      
        #endregion

        #region "void InitializeDataElements"
        protected void InitializeDataElements()
        {
            //secondaryBitMap = "";		
            m_Var_PrimaryAccountNum = InitalizeVarDEStruct();       //bit #2
            m_ProcessingCode = "";							        //bit #3
            m_TransactionAmt = "";							        //bit #4
            m_TransmissionDateNTime = DateTime.Now.ToString("MMdd") + DateTime.Now.ToString("hhmmss"); //bit #7 
            m_SystemsTraceAuditNum = "";					        //bit #11 
            m_ExpirationDate = "";							        //bit #14          
            m_MerchantType = "";							        //bit #18
            m_AcquiringICCode = "";							        //bit #19
            m_POSEntryMode = "";							        //bit #22          
            m_Var_Track2Data = InitalizeVarDEStruct();		        //bit #35
            m_RetrievalRefNum = "";							        //bit #37
            m_AuthorizationIdentificationResponse = "";		        //bit #38
            m_ResponseCode = "";							        //bit #39 
            m_CardAcceptorTerminalIdentification = "";		        //bit #41
            m_CardAcceptorIdentificationCode = "";			        //bit #42
            m_CardAcceptorNameNLoc = "";					        //bit #43 
            m_Var_AdditionalResponseData = InitalizeVarDEStruct();  //bit #44
            m_Var_Track1Data = InitalizeVarDEStruct();		        //bit #45
            m_Var_AdditionalPrivateData = InitalizeVarDEStruct();   //bit #48               
            m_Var_AdditionalAmts = InitalizeVarDEStruct();	        //bit #54
            m_Var_UnknownBit060 = InitalizeVarDEStruct();	//bit #60
            m_Var_CustomPaymentService = InitalizeVarDEStruct();    //bit #62
            m_NetworkManagementInfoCode = "";				        //bit #70 
            m_OriginalDataElement = "";                             //bit #90 
            m_Var_AccountInfo1 = InitalizeVarDEStruct();			//bit #102
            m_Var_LoyaltyData = InitalizeVarDEStruct();				//bit #106
            m_Var_AdditionalLoyaltyData1 = InitalizeVarDEStruct();	//bit #107
            m_Var_AdditionalLoyaltyData2 = InitalizeVarDEStruct();	//bit #108
            m_Var_AdditionalLoyaltyData3 = InitalizeVarDEStruct();	//bit #109           
            m_Var_AVSCheckAuthData = InitalizeVarDEStruct();		//bit #123	
            m_Var_SupportingInformation = InitalizeVarDEStruct();	//bit #125
            m_Var_IssuerTraceData = InitalizeVarDEStruct();			//bit #126
            m_Var_AcquirerTraceData = InitalizeVarDEStruct();		//bit #127	
        }
        #endregion
    }
}
