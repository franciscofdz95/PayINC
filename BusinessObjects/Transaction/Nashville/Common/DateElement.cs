using System;

namespace PaymentXP.BusinessObjects.Nashville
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

        #region " Instance Variables "

        private NashvilleUtil m_Nashvilleutil = new NashvilleUtil();

        internal bool bResponse = false;
        internal static bool bValidData;
        internal static bool bSecondaryBitMap = false;

        public string MessageType;
        
        #endregion

        #region " Data Element Instance Variables "

        protected VarDataElement m_DE_002PrimaryAccountNum;      // Field #002 
        protected string m_DE_003ProcessingCode;                 // Field #003
        protected string m_DE_004TransactionAmt;                 // Field #004
        protected string m_DE_005UnknownBit5;                    // Field #005
        protected string m_DE_006UnknownBit6;                    // Field #006
        protected string m_DE_007TransmissionDateNTime;          // Field #007
        protected DateTime m_DE_007TransmissionDateNTimeDT;
        protected string m_DE_008UnknownBit8;                    // Field #008
        protected string m_DE_009UnknownBit9;                    // Field #009
        protected string m_DE_010UnknownBit10;                   // Field #010
        protected string m_DE_011SystemsTraceAuditNum;           // Field #011
        protected string m_DE_012TransmissionLocalDateNTime;     // Field #012
        protected string m_DE_013DateLocalTrans;                 // Field #013
        protected string m_DE_014ExpirationDate;                 // Field #014
        protected string m_DE_015UnknownBit15;                   // Field #015
        protected string m_DE_016UnknownBit16;                   // Field #016
        protected string m_DE_017UnknownBit17;                   // Field #017        
        protected string m_DE_018MerchantType;                   // Field #018
        protected string m_DE_019UnknownBit19;                   // Field #019   
        protected string m_DE_020UnknownBit20;                   // Field #020
        protected string m_DE_021UnknownBit21;                   // Field #021
        protected string m_DE_022POSEntryMode;                   // Field #022
        protected string m_DE_023CardSequenceNumber;             // Field #023
        protected string m_DE_024NetworkIntID;                   // Field #024
        protected string m_DE_025POSConditionCode;               // Field #025
        protected string m_DE_026UnknownBit26;                   // Field #026
        protected string m_DE_027UnknownBit27;                   // Field #027
        protected string m_DE_028UnknownBit28;                   // Field #028
        protected string m_DE_029UnknownBit29;                   // Field #029
        protected string m_DE_030UnknownBit30;                   // Field #030
        protected VarDataElement m_DE_031AcquirerReferenceData;  // Field #031
        protected VarDataElement m_DE_032AcquiringID;            // Field #032
        protected string m_DE_033UnknownBit33;                   // Field #033
        protected string m_DE_034UnknownBit34;                   // Field #034
        protected VarDataElement m_DE_035Track2Data;             // Field #035
        protected string m_DE_036UnknownBit36;                   // Field #036
        protected string m_DE_037RetrievalRefNum;                // Field #037
        protected string m_DE_038AuthCode;                       // Field #038
        protected string m_DE_039ResponseCode;                   // Field #039
        protected string m_DE_040UnknownBit40;                   // Field #040
        protected string m_DE_041CardAcceptorTerminalID;         // Field #041
        protected string m_DE_042CardAcceptorMerchantID;         // Field #042
        protected string m_DE_043CardAcceptorNameNLoc;           // Field #043
        protected VarDataElement m_DE_044AdditionalResponseData; // Field #044
        protected VarDataElement m_DE_045Track1Data;             // Field #045
        protected string m_DE_046UnknownBit46;                   // Field #046
        protected string m_DE_047UnknownBit47;                   // Field #047
        protected VarDataElement m_DE_048AdditionalPrivateData;  // Field #048
        protected string m_DE_049TransCurrencyCode;              // Field #049
        protected string m_DE_050UnknownBit50;                   // Field #050
        protected string m_DE_051UnknownBit51;                   // Field #051
        protected string m_DE_052PINData;                        // Field #052
        protected string m_DE_053UnknownBit53;                   // Field #053
        protected VarDataElement m_DE_054AdditionalAmts;         // Field #054       
        protected VarDataElement m_DE_055EMVData;                // Field #055
        protected string m_DE_056UnknownBit56;                   // Field #056
        protected string m_DE_057UnknownBit57;                   // Field #057
        protected string m_DE_058UnknownBit58;                   // Field #058
        protected VarDataElement m_DE_059MerchantZipCode;        // Field #059   
        protected string m_DE_060AdditionalPOSInfo;              // Field #060   
        protected string m_DE_061UnknownBit61;                   // Field #061
        protected string m_DE_062AdditionalPrivateData;          // Field #062        
        protected byte[] m_DE_063AdditionalPrivateData;          // Field #063   
        protected string m_DE_064UnknownBit64;                   // Field #064
        protected string m_DE_065nknownBit65;                    // Field #065
        protected string m_DE_066UnknownBit66;                   // Field #066
        protected string m_DE_067UnknownBit67;                   // Field #067
        protected string m_DE_068UnknownBit68;                   // Field #068
        protected string m_DE_069UnknownBit69;                   // Field #069
        protected string m_DE_070NetworkManaementInfoCode;       // Field #070
        protected string m_DE_071UnknownBit71;                   // Field #071
        protected string m_DE_072UnknownBit72;                   // Field #072
        protected string m_DE_073UnknownBit73;                   // Field #073
        protected string m_DE_074UnknownBit74;                   // Field #074
        protected string m_DE_075UnknownBit75;                   // Field #075
        protected string m_DE_076UnknownBit76;                   // Field #076
        protected string m_DE_077UnknownBit77;                   // Field #077
        protected string m_DE_078UnknownBit78;                   // Field #078
        protected string m_DE_079UnknownBit79;                   // Field #079
        protected string m_DE_080UnknownBit80;                   // Field #080
        protected string m_DE_081UnknownBit81;                   // Field #081
        protected string m_DE_082UnknownBit82;                   // Field #082
        protected string m_DE_083UnknownBit83;                   // Field #083
        protected string m_DE_084UnknownBit84;                   // Field #084
        protected string m_DE_085UnknownBit85;                   // Field #085
        protected string m_DE_086UnknownBit86;                   // Field #086
        protected string m_DE_087UnknownBit87;                   // Field #087
        protected string m_DE_088UnknownBit88;                   // Field #088
        protected string m_DE_089UnknownBit89;                   // Field #089
        protected string m_DE_090UnknownBit90;                   // Field #090
        protected string m_DE_091UnknownBit91;                   // Field #091
        protected string m_DE_092UnknownBit92;                   // Field #092
        protected string m_DE_093ResponseIndicator;              // Field #093
        protected string m_DE_094UnknownBit94;                   // Field #094
        protected string m_DE_095UnknownBit95;                   // Field #095
        protected VarDataElement m_DE_096KeyManagementData;      // Field #096
        protected string m_DE_097UnknownBit97;                   // Field #097
        protected string m_DE_098UnknownBit98;                   // Field #098
        protected string m_DE_099UnknownBit99;                   // Field #099
        protected VarDataElement m_DE_100ReceivingInstIDCode;    // Field #100
        protected string m_DE_101UnknownBit101;                  // Field #101
        protected string m_DE_102UnknownBit102;                  // Field #102
        protected string m_DE_103UnknownBit103;                  // Field #103
        protected string m_DE_104UnknownBit104;                  // Field #104
        protected string m_DE_105UnknownBit105;                  // Field #105
        protected string m_DE_106UnknownBit106;                  // Field #106
        protected string m_DE_107UnknownBit107;                  // Field #107
        protected string m_DE_108UnknownBit108;                  // Field #108
        protected string m_DE_109UnknownBit109;                  // Field #109
        protected string m_DE_110UnknownBit110;                  // Field #110
        protected string m_DE_111UnknownBit111;                  // Field #111
        protected string m_DE_112UnknownBit112;                  // Field #112
        protected string m_DE_113UnknownBit113;                  // Field #113
        protected string m_DE_114UnknownBit114;                  // Field #114
        protected string m_DE_115UnknownBit115;                  // Field #115
        protected string m_DE_116UnknownBit116;                  // Field #116
        protected string m_DE_117UnknownBit117;                  // Field #117
        protected string m_DE_118UnknownBit118;                  // Field #118
        protected string m_DE_119UnknownBit119;                  // Field #119
        protected string m_DE_120UnknownBit120;                  // Field #120
        protected string m_DE_121UnknownBit121;                  // Field #121
        protected string m_DE_122UnknownBit122;                  // Field #122
        protected string m_DE_123UnknownBit123;                  // Field #123
        protected string m_DE_124UnknownBit124;                  // Field #124
        protected string m_DE_125UnknownBit125;                  // Field #125
        protected string m_DE_126UnknownBit126;                  // Field #126
        protected string m_DE_127UnknownBit127;                  // Field #127
        protected string m_DE_128UnknownBit128;                  // Field #128

        protected string m_DE_063Table14Data;                    // Field #063
        protected string m_DE_063Table22Data;                    // Field #063
        protected string m_DE_063Table49Data;                    // Field #063
        protected string m_DE_063Table55Data;                    // Field #063
        protected string m_DE_063Table60Data;                    // Field #063
        protected string m_DE_063Table68Data;                    // Field #063  DM-1392        
        protected string m_DE_063TableDSData;                    // Field #063        
        protected string m_DE_063TableVIData;                    // Field #063        
        protected string m_DE_063TableMCData;                    // Field #063  DM-3762 Emanuel

        protected string m_InitialMessageType;

        #endregion

        #region " Data Element Name "
        internal static string[] DataElementsName = new string[129]
		{
			"",
			"(001) Secondary Bitmap",					    //Field #001
			"(002) Primary Account Number",			        //Field #002
			"(003) Processing Code",					    //Field #003
			"(004) Amount of Transaction",			        //Field #004
			"(005) Unknown Field",						    //Field #005
			"(006) Unknown Field",						    //Field #006
			"(007) Transmission Date/Time",  		        //Field #007  
			"(008) Unknown Field",							//Field #008
			"(009) Unknown Field",							//Field #009
			"(010) Unknown Field",							//Field #010 
			"(011) Systems Trace Audit Number",		        //Field #011
			"(012) Time, Local Transmission",				//Field #012
			"(013) Date, Local Transmission",				//Field #013
			"(014) Card Expiration Date",					//Field #014
			"(015) Unknown Field",					        //Field #015
			"(016) Unknown Field",							//Field #016
			"(017) Unknown Field",							//Field #017
			"(018) Merchant Category Code",					//Field #018
			"(019) Unknown Field",                          //Field #019
			"(020) Unknown Field",							//Field #020
			"(021) Unknown Field",							//Field #021
			"(022) POS Entry Mode",		                    //Field #022
            "(023) Card Sequence Number",				    //Field #023 				 
			"(024) Network International ID",				//Field #024
			"(025) POS Condition Code",					    //Field #025 
			"(026) Unknown Field",							//Field #026
			"(027) Unknown Field",                          //Field #027
            "(028) Unknown Field",                          //Field #028
            "(029) Unknown Field",                          //Field #029
            "(030) Unknown Field",                          //Field #030
            "(031) Acquirer Reference Data",				//Field #031
			"(032) Acquiring ID",							//Field #032
			"(033) Unknown Field",							//Field #033
			"(034) Unknown Field",							//Field #034
			"(035) Track 2 Data",						    //Field #035
			"(036) Unknown Field",							//Field #036
			"(037) Retrieval Reference Number",		        //Field #037
			"(038) Authorization Identification Response",  //Field #038				 
			"(039) Response Code",					        //Field #039					 
			"(040) Unknown Field",							//Field #040
			"(041) Terminal ID",                            //Field #041
			"(042) Merchant ID",                            //Field #042
			"(043) Alternative Merchant Name/Location",	    //Field #043
			"(044) Additional Response Data",			    //Field #044					 
			"(045) Track 1 Data",						    //Field #045
			"(046) Unknown Field",                          //Field #046
            "(047) Unknown Field",							//Field #047			 
			"(048) FDR Private Use Data Element",		    //Field #048			 
			"(049) Transaction Currency Code",		        //Field #049	 
			"(050) Unknown Field",							//Field #050
			"(051) Unknown Field",							//Field #051
			"(052) Encrypted Pin Data",						//Field #052
			"(053) Unknown Field",							//Field #053
			"(054) Additional Amounts",                     //Field #054 
			"(055) EMV Data",				                //Field #055
			"(056) Unknown Field",						    //Field #056
			"(057) Unknown Field",                          //Field #057
            "(058) Unknown Field",                          //Field #058
            "(059) Merchant Zip/Postal Code",				//Field #059  
			"(060) Additional POS Information",				//Field #060
			"(061) Unknown Field",			                //Field #061		 
			"(062) FDR Private Use Data Element",		    //Field #062
			"(063) FDR Private Use Data Element",		    //Field #063 
			"(064) Unknown Field",							//Field #064
			"(065) Unknown Field",							//Field #065
			"(066) Unknown Field",                          //Field #066
            "(067) Unknown Field",                          //Field #067
            "(068) Unknown Field",							//Field #068
			"(069) Unknown Field",							//Field #069
			"(070) Network Managment Information Code",     //Field #070
			"(071) Unknown Field",                          //Field #071
            "(072) Unknown Field",                          //Field #072
            "(073) Unknown Field",                          //Field #073
            "(074) Unknown Field",                          //Field #074
            "(075) Unknown Field",                          //Field #075
            "(076) Unknown Field",                          //Field #076
            "(077) Unknown Field",                          //Field #077
            "(078) Unknown Field",                          //Field #078
            "(079) Unknown Field",                          //Field #079
            "(080) Unknown Field",                          //Field #080
            "(081) Unknown Field",                          //Field #081
            "(082) Unknown Field",                          //Field #082
            "(083) Unknown Field",                          //Field #083
            "(084) Unknown Field",                          //Field #084
            "(085) Unknown Field",                          //Field #085
            "(086) Unknown Field",                          //Field #086
            "(087) Unknown Field",                          //Field #087
            "(088) Unknown Field",                          //Field #088
            "(089) Unknown Field",                          //Field #089
            "(090) Unknown Field",                          //Field #090
            "(091) Unknown Field",                          //Field #091
            "(092) Unknown Field",                          //Field #092
            "(093) Response Indicator",                     //Field #093
            "(094) Unknown Field",                          //Field #094
            "(095) Unknown Field",                          //Field #095
            "(096) Key Management Data",                    //Field #096
            "(097) Unknown Field",                          //Field #097
            "(098) Unknown Field",                          //Field #098
            "(099) Unknown Field",                          //Field #099
            "(100) Receiving Institution ID Code",          //Field #100
            "(101) Unknown Field",                          //Field #101
            "(102) Unknown Field",                          //Field #102
            "(103) Unknown Field",                          //Field #103
            "(104) Unknown Field",                          //Field #104
            "(105) Unknown Field",                          //Field #105
            "(106) Unknown Field",                          //Field #106
            "(107) Unknown Field",                          //Field #107
            "(108) Unknown Field",                          //Field #108
            "(109) Unknown Field",                          //Field #109
            "(110) Unknown Field",                          //Field #110
            "(111) Unknown Field",                          //Field #111
            "(112) Unknown Field",                          //Field #112
            "(113) Unknown Field",                          //Field #113
            "(114) Unknown Field",                          //Field #114
            "(115) Unknown Field",                          //Field #115
            "(116) Unknown Field",                          //Field #116
            "(117) Unknown Field",                          //Field #117
            "(118) Unknown Field",                          //Field #118
            "(119) Unknown Field",                          //Field #119
            "(120) Unknown Field",                          //Field #120
            "(121) Unknown Field",                          //Field #121
            "(122) Unknown Field",                          //Field #122
            "(123) Unknown Field",                          //Field #123
            "(124) Unknown Field",                          //Field #124
            "(125) Unknown Field",                          //Field #125
            "(126) Unknown Field",                          //Field #126
            "(127) Unknown Field",                          //Field #127
            "(128) Unknown Field"                           //Field #128
		};
        #endregion

        #region " enum Data Element Index "
        public enum BitNum
        {
            bn_001SecondaryBitMap = 1,
            bn_002PrimaryAccountNum = 2,
            bn_003ProcessingCode = 3,
            bn_004TransactionAmt = 4,
            bn_005UnknownBit5 = 5,
            bn_006UnknownBit6 = 6,
            bn_007TransmissionDateNTime = 7,
            bn_008UnknownBit8 = 8,
            bn_009UnknownBit9 = 9,
            bn_010UnknownBit10 = 10,
            bn_011SystemsTraceAuditNum = 11,
            bn_012TransmissionLocalDateNTime = 12,
            bn_013DateLocalTrans = 13,
            bn_014ExpirationDate = 14,
            bn_015UnknownBit15 = 15,
            bn_016UnknownBit16 = 16,
            bn_017UnknownBit17 = 17,
            bn_018MerchantType = 18,
            bn_019UnknownBit19 = 19,
            bn_020UnknownBit20 = 20,
            bn_021UnknownBit21 = 21,
            bn_022POSEntryMode = 22,
            bn_023CardSequenceNumber = 21,
            bn_024NetworkIntID = 24,
            bn_025POSConditionCode = 25,
            bn_026UnknownBit26 = 26,
            bn_027UnknownBit27 = 27,
            bn_028UnknownBit28 = 28,
            bn_029UnknownBit29 = 29,
            bn_030UnknownBit30 = 30,
            bn_031AcquirerReferenceData = 31,
            bn_032AcquiringID = 32,
            bn_033UnknownBit33 = 33,
            bn_034UnknownBit34 = 34,
            bn_035Track2Data = 35,
            bn_036UnknownBit36 = 36,
            bn_037RetrievalRefNum = 37,
            bn_038AuthCode = 38,
            bn_039ResponseCode = 39,
            bn_040UnknownBit40 = 40,
            bn_041CardAcceptorTerminalID = 41,
            bn_042CardAcceptorMerchantID = 42,
            bn_043CardAcceptorNameNLoc = 43,
            bn_044AdditionalResponseData = 44,
            bn_045Track1Data = 45,
            bn_046UnknownBit46 = 46,
            bn_047UnknownBit47 = 47,
            bn_048AdditionalPrivateData = 48,
            bn_049TransCurrencyCode = 49,
            bn_050UnknownBit50 = 50,
            bn_051UnknownBit51 = 51,
            bn_052PINData = 52,
            bn_053UnknownBit53 = 53,
            bn_054AdditionalAmt = 54,
            bn_055EMVData = 55,
            bn_056UnknownBit56 = 56,
            bn_057UnknownBit57 = 57,
            bn_058UnknownBit58 = 58,
            bn_059MerchantZipCode = 59,
            bn_060AdditionalPOSInfo = 60,
            bn_061UnknownBit61 = 61,
            bn_062AdditionalPrivateData = 62,
            bn_063AdditionalPrivateData = 63,
            bn_064UnknownBit64 = 64,
            bn_065UnknownBit65 = 65,
            bn_066UnknownBit66 = 66,
            bn_067UnknownBit67 = 67,
            bn_068UnknownBit68 = 68,
            bn_069UnknownBit69 = 69,
            bn_070NetworkManagementInfoCode = 70,
            bn_071UnknownBit71 = 71,
            bn_072UnknownBit72 = 72,
            bn_073UnknownBit73 = 73,
            bn_074UnknownBit74 = 74,
            bn_075UnknownBit75 = 75,
            bn_076UnknownBit76 = 76,
            bn_077UnknownBit77 = 77,
            bn_078UnknownBit78 = 78,
            bn_079UnknownBit79 = 79,
            bn_080UnknownBit80 = 80,
            bn_081UnknownBit81 = 81,
            bn_082UnknownBit82 = 82,
            bn_083UnknownBit83 = 83,
            bn_084UnknownBit84 = 84,
            bn_085UnknownBit85 = 85,
            bn_086UnknownBit86 = 86,
            bn_087UnknownBit87 = 87,
            bn_088UnknownBit88 = 88,
            bn_089UnknownBit89 = 89,
            bn_090UnknownBit90 = 90,
            bn_091UnknownBit91 = 91,
            bn_092UnknownBit92 = 92,
            bn_093ResponseIndicator = 93,
            bn_094UnknownBit94 = 94,
            bn_095UnknownBit95 = 95,
            bn_096KeyManagementData = 96,
            bn_097UnknownBit97 = 97,
            bn_098UnknownBit98 = 98,
            bn_099UnknownBit99 = 99,
            bn_100ReceivingInstIDCode = 100,
            bn_101UnknownBit101 = 101,
            bn_102UnknownBit102 = 102,
            bn_103UnknownBit103 = 103,
            bn_104UnknownBit104 = 104,
            bn_105UnknownBit105 = 105,
            bn_106UnknownBit106 = 106,
            bn_107UnknownBit107 = 107,
            bn_108UnknownBit108 = 108,
            bn_109UnknownBit109 = 109,
            bn_110UnknownBit110 = 110,
            bn_111UnknownBit111 = 111,
            bn_112UnknownBit112 = 112,
            bn_113UnknownBit113 = 113,
            bn_114UnknownBit114 = 114,
            bn_115UnknownBit115 = 115,
            bn_116UnknownBit116 = 116,
            bn_117UnknownBit117 = 117,
            bn_118UnknownBit118 = 118,
            bn_119UnknownBit119 = 119,
            bn_120UnknownBit120 = 120,
            bn_121UnknownBit121 = 121,
            bn_122UnknownBit122 = 122,
            bn_123UnknownBit123 = 123,
            bn_124UnknownBit124 = 124,
            bn_125UnknownBit125 = 125,
            bn_126UnknownBit126 = 126,
            bn_127UnknownBit127 = 127,
            bn_128UnknownBit128 = 128
        }
        #endregion

        #region " enum Data Element Length "
        public enum DESize
        {
            //ds_001SecondaryBitMap = 1, 
            ds_002PrimaryAccountNum = 19,            // Numeric BCD - LLVar (BCD)
            ds_003ProcessingCode = 6,                // Numeric BCD 
            ds_004TransactionAmt = 12,               // Numeric BCD 
            ds_005UnknownBit5 = 0,                   // UNKNOWN
            ds_006UnknownBit6 = 0,                   // UNKNOWN
            ds_007TransmissionDateNTime = 10,        // Numeric BCD
            ds_008UnknownBit8 = 0,                   // UNKNOWN
            ds_009UnknownBit9 = 0,                   // UNKNOWN
            ds_010UnknownBit10 = 0,                  // UNKNOWN
            ds_011SystemsTraceAuditNum = 6,          // Numeric BCD
            ds_012TransmissionLocalDateNTime = 6,    // Numeric BCD (hhmmss)
            ds_013DateLocalTrans = 4,                // Numeric BCD (MMDD)
            ds_014ExpirationDate = 4,                // Numeric BCD (YYMM)
            ds_015UnknownBit15 = 0,                  // UNKNOWN
            ds_016UnknownBit16 = 0,                  // UNKNOWN
            ds_017UnknownBit17 = 0,                  // UNKNOWN
            ds_018MerchantType = 4,                  // Numeric BCD
            ds_019UnknownBit19 = 0,                  // UNKNOWN
            ds_020UnknownBit20 = 0,                  // UNKNOWN
            ds_021UnknownBit21 = 0,                  // UNKNOWN
            ds_022POSEntryMode = 4,                  // Numeric BCD orig length is 3
            ds_023CardSequenceNumber = 4,            // Numeric BCD orig length is 3
            ds_024NetworkIntID = 4,                  // Numeric BCD orig length is 3
            ds_025POSConditionCode = 2,              // Numeric BCD 
            ds_026UnknownBit26 = 0,                  // UNKNOWN
            ds_027UnknownBit27 = 0,                  // UNKNOWN
            ds_028UnknownBit28 = 0,                  // UNKNOWN
            ds_029UnknownBit29 = 0,                  // UNKNOWN
            ds_030UnknownBit30 = 0,                  // UNKNOWN
            ds_031AcquirerReferenceData = 99,        // Alphanumeric ASCII (LLVar BCD)
            ds_032AcquiringID = 12,                  // Numeric BCD (LLVar)
            ds_033UnknownBit33 = 0,                  // UNKNOWN
            ds_034UnknownBit34 = 0,                  // UNKNOWN
            ds_035Track2Data = 37,                   // Alphanumeric Special Chars (LLVar BCD)
            ds_036UnknownBit36 = 0,                  // UNKNOWN
            ds_037RetrievalRefNum = 12,              // Alphanumeric ASCII
            ds_038AuthCode = 6,                      // Alphanumeric ASCII
            ds_039ResponseCode = 2,                  // Alphanumeric ASCII
            ds_040UnknownBit40 = 0,                  // UNKNOWN
            ds_041CardAcceptorTerminalID = 8,        // Alphanumeric ASCII
             ds_042CardAcceptorMerchantID = 15,       // Alphanumeric ASCII
            ds_043CardAcceptorNameNLoc = 107,        // Alphanumeric ASCII
            ds_044AdditionalResponseData = 1,        // Alphanumeric ASCII (LLLVar)
            ds_045Track1Data = 76,                   // Alphanumeric Special Chars ASCII (LLVar)
            ds_046UnknownBit46 = 0,                  // UNKNOWN
            ds_047UnknownBit47 = 0,                  // UNKNOWN
            ds_048AdditionalPrivateData = 48,        // ???
            ds_049TransCurrencyCode = 4,             // Numeric BCD orig length is 3
            ds_050UnknownBit50 = 0,                  // -
            ds_051UnknownBit51 = 0,                  // -
            ds_052PINData = 64,                      // Binary (64)
            ds_053UnknownBit53 = 0,                  // - 
            ds_054AdditionalAmt = 12,                // Numeric ASCII (LLLVar)
            ds_055EMVData = 999,                     // Numeric ASCII (LLLVar)
            ds_056UnknownBit56 = 0,                  // -
            ds_057UnknownBit57 = 0,                  // -
            ds_058UnknownBit58 = 0,                  // -
            ds_059MerchantZipCode = 9,               // Alphanumeric ASCII (LLVar) 0x09
            ds_060AdditionalPOSInfo = 2,             // Numeric BCD
            ds_061UnknownBit61 = 0,                  // -
            ds_062AdditionalPrivateData = 0,         // ???
            ds_063AdditionalPrivateData = 999,       //
            ds_064UnknownBit64 = 0,                  // -
            ds_065UnknownBit65 = 0,                  // -
            ds_066UnknownBit66 = 0,                  // -
            ds_067UnknownBit67 = 0,                  // -
            ds_068UnknownBit68 = 0,                  // -
            ds_069UnknownBit69 = 0,                  // -
            ds_070NetworkManagementInfoCode = 4,     // Numeric BCD
            ds_071UnknownBit71 = 0,                  // -
            ds_072UnknownBit72 = 0,                  // -
            ds_073UnknownBit73 = 0,                  // -
            ds_074UnknownBit74 = 0,                  // -
            ds_075UnknownBit75 = 0,                  // -
            ds_076UnknownBit76 = 0,                  // -
            ds_077UnknownBit77 = 0,                  // -
            ds_078UnknownBit78 = 0,                  // -
            ds_079UnknownBit79 = 0,                  // -
            ds_080UnknownBit80 = 0,                  // -
            ds_081UnknownBit81 = 0,                  // -
            ds_082UnknownBit82 = 0,                  // -
            ds_083UnknownBit83 = 0,                  // -
            ds_084UnknownBit84 = 0,                  // -
            ds_085UnknownBit85 = 0,                  // -
            ds_086UnknownBit86 = 0,                  // -
            ds_087UnknownBit87 = 0,                  // -
            ds_088UnknownBit88 = 0,                  // -
            ds_089UnknownBit89 = 0,                  // -
            ds_090UnknownBit90 = 0,                  // -
            ds_091UnknownBit91 = 0,                  // -
            ds_092UnknownBit92 = 0,                  // -
            ds_093ResponseIndicator = 5,             // Alphanumeric ASCII
            ds_094UnknownBit94 = 0,                  // -
            ds_095UnknownBit95 = 0,                  // -
            ds_096KeyManagementData = 18,            // Binary (LLVar)
            ds_097UnknownBit97 = 0,                  // -
            ds_098UnknownBit98 = 0,                  // -
            ds_099UnknownBit99 = 0,                  // -
            ds_100ReceivingInstIDCode = 11,          // Numeric BCD (LLVar)
            ds_101UnknownBit101 = 0,                 // -
            ds_102UnknownBit102 = 0,                 // -
            ds_103UnknownBit103 = 0,                 // -
            ds_104UnknownBit104 = 0,                 // -
            ds_105UnknownBit105 = 0,                 // -
            ds_106UnknownBit106 = 0,                 // -
            ds_107UnknownBit107 = 0,                 // -
            ds_108UnknownBit108 = 0,                 // -
            ds_109UnknownBit109 = 0,                 // -
            ds_110UnknownBit110 = 0,                 // -
            ds_111UnknownBit111 = 0,                 // -
            ds_112UnknownBit112 = 0,                 // -
            ds_113UnknownBit113 = 0,                 // -
            ds_114UnknownBit114 = 0,                 // -
            ds_115UnknownBit115 = 0,                 // -
            ds_116UnknownBit116 = 0,                 // -
            ds_117UnknownBit117 = 0,                 // -
            ds_118UnknownBit118 = 0,                 // -
            ds_119UnknownBit119 = 0,                 // -
            ds_120UnknownBit120 = 0,                 // -
            ds_121UnknownBit121 = 0,                 // -
            ds_122UnknownBit122 = 0,                 // -
            ds_123UnknownBit123 = 0,                 // -
            ds_124UnknownBit124 = 0,                 // -
            ds_125UnknownBit125 = 0,                 // -
            ds_126UnknownBit126 = 0,                 // -
            ds_127UnknownBit127 = 0,// -
            ds_128UnknownBit128 = 0 // -
        }
        #endregion

        #region " enum Variable Length Format "
        public enum Format		//Store the actual size of variable Data Elements
        {
            LLVAR = 2,
            LLLVAR = 3
        }
        #endregion

        #region " struct Variable Data Element "
        public struct VarDataElement
        {
            public string Name;
            public string Size;
        }
        #endregion

        #region " void InitializeDataElements "
        protected void InitializeDataElements()
        {
            //secondaryBitMap = "";		
            m_DE_002PrimaryAccountNum = InitalizeVarDEStruct();              // bit #002
            m_DE_003ProcessingCode = string.Empty;							 // bit #003            
            m_DE_004TransactionAmt = string.Empty;						     // bit #004
            m_DE_005UnknownBit5 = string.Empty;                              // bit #005
            m_DE_006UnknownBit6 = string.Empty;                              // bit #006
            m_DE_007TransmissionDateNTime = string.Empty;                    // bit #007
            m_DE_007TransmissionDateNTimeDT = DateTime.MinValue;
            m_DE_008UnknownBit8 = string.Empty;                              // bit #008
            m_DE_009UnknownBit9 = string.Empty;                              // bit #009
            m_DE_010UnknownBit10 = string.Empty;                             // bit #010
            m_DE_011SystemsTraceAuditNum = string.Empty;					 // bit #011 
            m_DE_012TransmissionLocalDateNTime = string.Empty;               // bit #012
            m_DE_013DateLocalTrans = string.Empty;                           // bit #013
            m_DE_014ExpirationDate = string.Empty;							 // bit #014  
            m_DE_015UnknownBit15 = string.Empty;                             // bit #015
            m_DE_016UnknownBit16 = string.Empty;                             // bit #016
            m_DE_017UnknownBit17 = string.Empty;                             // bit #017
            m_DE_018MerchantType = string.Empty;							 // bit #018
            m_DE_019UnknownBit19 = string.Empty;							 // bit #019
            m_DE_020UnknownBit20 = string.Empty;                             // bit #020
            m_DE_021UnknownBit21 = string.Empty;                             // bit #021
            m_DE_022POSEntryMode = string.Empty;							 // bit #022          
            m_DE_023CardSequenceNumber = string.Empty;                       // bit #023
            m_DE_024NetworkIntID = string.Empty;                             // bit #024
            m_DE_025POSConditionCode = string.Empty;                         // bit #025
            m_DE_026UnknownBit26 = string.Empty;                             // bit #026
            m_DE_027UnknownBit27 = string.Empty;                             // bit #027
            m_DE_028UnknownBit28 = string.Empty;                             // bit #028
            m_DE_029UnknownBit29 = string.Empty;                             // bit #029
            m_DE_030UnknownBit30 = string.Empty;                             // bit #030
            m_DE_031AcquirerReferenceData = InitalizeVarDEStruct();          // bit #031
            m_DE_032AcquiringID = InitalizeVarDEStruct();                    // bit #032
            m_DE_033UnknownBit33 = string.Empty;                             // bit #033
            m_DE_034UnknownBit34 = string.Empty;                             // bit #034
            m_DE_035Track2Data = InitalizeVarDEStruct();		             // bit #035
            m_DE_036UnknownBit36 = string.Empty;                             // bit #036
            m_DE_037RetrievalRefNum = string.Empty;							 // bit #037
            m_DE_038AuthCode = string.Empty;		                         // bit #038
            m_DE_039ResponseCode = string.Empty;							 // bit #039 
            m_DE_040UnknownBit40 = string.Empty;                             // bit #040
            m_DE_041CardAcceptorTerminalID = string.Empty;		             // bit #041
            m_DE_042CardAcceptorMerchantID = string.Empty;			         // bit #042
            m_DE_043CardAcceptorNameNLoc = string.Empty;					 // bit #043 
            m_DE_044AdditionalResponseData = InitalizeVarDEStruct();         // bit #044
            m_DE_045Track1Data = InitalizeVarDEStruct();		             // bit #045
            m_DE_046UnknownBit46 = string.Empty;                             // bit #046
            m_DE_047UnknownBit47 = string.Empty;                             // bit #047
            m_DE_048AdditionalPrivateData = InitalizeVarDEStruct();          // bit #048               
            m_DE_049TransCurrencyCode = string.Empty;                        // bit #049
            m_DE_050UnknownBit50 = string.Empty;                             // bit #050
            m_DE_051UnknownBit51 = string.Empty;                             // bit #051
            m_DE_052PINData = string.Empty;                                  // bit #052
            m_DE_053UnknownBit53 = string.Empty;                             // bit #053
            m_DE_054AdditionalAmts = InitalizeVarDEStruct();	             // bit #054
            m_DE_055EMVData = InitalizeVarDEStruct();                        // bit #055
            m_DE_056UnknownBit56 = string.Empty;                             // bit #056
            m_DE_057UnknownBit57 = string.Empty;                             // bit #057
            m_DE_058UnknownBit58 = string.Empty;                             // bit #058
            m_DE_059MerchantZipCode = InitalizeVarDEStruct();                // bit #059
            m_DE_060AdditionalPOSInfo = string.Empty;                        // bit #060
            m_DE_061UnknownBit61 = string.Empty;                             // bit #061
            m_DE_062AdditionalPrivateData = string.Empty;                    // bit #062
            m_DE_063AdditionalPrivateData = null;                            // bit #063
            m_DE_064UnknownBit64 = string.Empty;                             // bit #064
            m_DE_065nknownBit65 = string.Empty;                              // bit #065
            m_DE_066UnknownBit66 = string.Empty;                             // bit #066
            m_DE_067UnknownBit67 = string.Empty;                             // bit #067
            m_DE_068UnknownBit68 = string.Empty;                             // bit #068
            m_DE_069UnknownBit69 = string.Empty;                             // bit #069
            m_DE_070NetworkManaementInfoCode = string.Empty;				 // bit #070
            m_DE_071UnknownBit71 = string.Empty;                             // bit #071
            m_DE_072UnknownBit72 = string.Empty;                             // bit #072
            m_DE_073UnknownBit73 = string.Empty;                             // bit #073
            m_DE_074UnknownBit74 = string.Empty;                             // bit #074
            m_DE_075UnknownBit75 = string.Empty;                             // bit #075
            m_DE_076UnknownBit76 = string.Empty;                             // bit #076
            m_DE_077UnknownBit77 = string.Empty;                             // bit #077
            m_DE_078UnknownBit78 = string.Empty;                             // bit #078
            m_DE_079UnknownBit79 = string.Empty;                             // bit #079
            m_DE_080UnknownBit80 = string.Empty;                             // bit #080
            m_DE_081UnknownBit81 = string.Empty;                             // bit #081
            m_DE_082UnknownBit82 = string.Empty;                             // bit #082
            m_DE_083UnknownBit83 = string.Empty;                             // bit #083
            m_DE_084UnknownBit84 = string.Empty;                             // bit #084
            m_DE_085UnknownBit85 = string.Empty;                             // bit #085
            m_DE_086UnknownBit86 = string.Empty;                             // bit #086            
            m_DE_087UnknownBit87 = string.Empty;                             // bit #087
            m_DE_088UnknownBit88 = string.Empty;                             // bit #088
            m_DE_089UnknownBit89 = string.Empty;                             // bit #089
            m_DE_090UnknownBit90 = string.Empty;                             // bit #090
            m_DE_091UnknownBit91 = string.Empty;                             // bit #091
            m_DE_092UnknownBit92 = string.Empty;                             // bit #092
            m_DE_093ResponseIndicator = string.Empty;                        // bit #093
            m_DE_094UnknownBit94 = string.Empty;                             // bit #094
            m_DE_095UnknownBit95 = string.Empty;                             // bit #095
            m_DE_096KeyManagementData = InitalizeVarDEStruct();              // bit #096
            m_DE_097UnknownBit97 = string.Empty;                             // bit #097
            m_DE_098UnknownBit98 = string.Empty;                             // bit #098
            m_DE_099UnknownBit99 = string.Empty;                             // bit #099
            m_DE_100ReceivingInstIDCode = InitalizeVarDEStruct();            // bit #100
            m_DE_101UnknownBit101 = string.Empty;                            // bit #101
            m_DE_102UnknownBit102 = string.Empty;			                 // bit #102
            m_DE_103UnknownBit103 = string.Empty;                            // bit #103
            m_DE_104UnknownBit104 = string.Empty;                            // bit #104
            m_DE_105UnknownBit105 = string.Empty;                            // bit #105
            m_DE_106UnknownBit106 = string.Empty;				             // bit #106
            m_DE_107UnknownBit107 = string.Empty;	                         // bit #107
            m_DE_108UnknownBit108 = string.Empty;	                         // bit #108
            m_DE_109UnknownBit109 = string.Empty;	                         // bit #109           
            m_DE_110UnknownBit110 = string.Empty;	                         // bit #110
            m_DE_111UnknownBit111 = string.Empty;	                         // bit #111
            m_DE_112UnknownBit112 = string.Empty;	                         // bit #112
            m_DE_113UnknownBit113 = string.Empty;	                         // bit #113
            m_DE_114UnknownBit114 = string.Empty;	                         // bit #114
            m_DE_115UnknownBit115 = string.Empty;	                         // bit #115
            m_DE_116UnknownBit116 = string.Empty;	                         // bit #116
            m_DE_117UnknownBit117 = string.Empty;	                         // bit #117
            m_DE_118UnknownBit118 = string.Empty;	                         // bit #118
            m_DE_119UnknownBit119 = string.Empty;	                         // bit #119
            m_DE_120UnknownBit120 = string.Empty;	                         // bit #120
            m_DE_121UnknownBit121 = string.Empty;	                         // bit #121
            m_DE_122UnknownBit122 = string.Empty;	                         // bit #122
            m_DE_123UnknownBit123 = string.Empty;		                     // bit #123	
            m_DE_124UnknownBit124 = string.Empty;                            // bit #124
            m_DE_125UnknownBit125 = string.Empty;	                         // bit #125
            m_DE_126UnknownBit126 = string.Empty;			                 // bit #126
            m_DE_127UnknownBit127 = string.Empty;		                     // bit #127	
            m_DE_128UnknownBit128 = string.Empty;		                     // bit #128
        }
        #endregion

        #region " Data Element Get/Set "

        public VarDataElement DE_002PrimaryAccountNum
        {
            get { return (m_DE_002PrimaryAccountNum); }
            internal set
            {
                m_DE_002PrimaryAccountNum = value;

                if (!bResponse)
                {                                        
                    m_Nashvilleutil.ValidateAlphaNumericVARField(m_DE_002PrimaryAccountNum.Name, (int)DESize.ds_002PrimaryAccountNum, BitNum.bn_002PrimaryAccountNum);
                    
                    if (bValidData)
                        m_DE_002PrimaryAccountNum.Size = SetLL_VarDataSize(m_DE_002PrimaryAccountNum.Name);

                    //if (m_DE_002PrimaryAccountNum.Name.Length % 2 == 1)
                    //    m_DE_002PrimaryAccountNum.Name = m_DE_002PrimaryAccountNum.Name.PadRight(m_DE_002PrimaryAccountNum.Name.Length + 1, '0');
                }
            }
        }

        public string DE_002PrimaryAccountNumStr
        {
            get { return (m_DE_002PrimaryAccountNum.Name); }
            set { DE_002PrimaryAccountNum = SetVarDataElement(value, ""); }
        }

        public string DE_003ProcessingCode
        {
            get { return (m_DE_003ProcessingCode); }
            set
            {
                m_DE_003ProcessingCode = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_003ProcessingCode, (int)DESize.ds_003ProcessingCode, BitNum.bn_003ProcessingCode);
            }
        }

        public string DE_004TransactionAmt
        {
            get { return (m_DE_004TransactionAmt); }
            set
            {                
                if (!bResponse)
                    m_Nashvilleutil.ValidateDecimalField(value, 0.00M, 9999999999.99M, BitNum.bn_004TransactionAmt);

                if (DataElement.bValidData)
                {
                    double dAmount = double.Parse(value) * 100;
                    m_DE_004TransactionAmt = dAmount.ToString().PadLeft(12, '0');
                }
            }
        }

        public string DE_005UnknownBit5
        {
            get { return (m_DE_005UnknownBit5); }
            set
            {
                m_DE_005UnknownBit5 = value;                
            }
        }

        public string DE_005UnknownBit6
        {
            get { return (m_DE_006UnknownBit6); }
            set
            {
                m_DE_006UnknownBit6 = value;
            }
        } 

        public string DE_007TransmissionDateNTime
        {
            get { return (m_DE_007TransmissionDateNTime); }
            internal set
            {
                m_DE_007TransmissionDateNTime = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_007TransmissionDateNTime, (int)DESize.ds_007TransmissionDateNTime, BitNum.bn_007TransmissionDateNTime);
            }
        }

        public DateTime DE_007TransmissionDateNTimeDT
        {
            get { return m_DE_007TransmissionDateNTimeDT; }
            set
            {
                m_DE_007TransmissionDateNTimeDT = value;
                DE_007TransmissionDateNTime = m_DE_007TransmissionDateNTimeDT.ToString("MMddHHmmss");		//Format MMddhhmmss
                //DE_012TransmissionLocalDateNTime = m_DE_007TransmissionDateNTimeDT.ToString("hhmmss");		//Format hhmmss
                //DE_013DateLocalTrans = m_DE_007TransmissionDateNTimeDT.ToString("MMdd");
            }
        }

        public string DE_008UnknownBit8
        {
            get { return (m_DE_008UnknownBit8); }
            set
            {
                m_DE_008UnknownBit8 = value;
            }
        }

        public string DE_009UnknownBit9
        {
            get { return (m_DE_009UnknownBit9); }
            set
            {
                m_DE_009UnknownBit9 = value;
            }
        }

        public string DE_010UnknownBit10
        {
            get { return (m_DE_010UnknownBit10); }
            set
            {
                m_DE_010UnknownBit10 = value;
            }
        } 

        public string DE_011SystemsTraceAuditNum
        {
            get { return (m_DE_011SystemsTraceAuditNum); }
            set
            {
                if ((value.Length) < 6)
                    m_DE_011SystemsTraceAuditNum = value.PadLeft(6, '0');
                else
                    if (value.Length > 6)
                        m_DE_011SystemsTraceAuditNum = value.Substring(value.Length - 6, 6);
                    else
                        m_DE_011SystemsTraceAuditNum = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_011SystemsTraceAuditNum, (int)DESize.ds_011SystemsTraceAuditNum, BitNum.bn_011SystemsTraceAuditNum);
            }
        }

        public string DE_012TransmissionLocalDateNTime
        {
            get { return m_DE_012TransmissionLocalDateNTime; }
            internal set 
            {
                m_DE_012TransmissionLocalDateNTime = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_012TransmissionLocalDateNTime, (int)DESize.ds_012TransmissionLocalDateNTime, BitNum.bn_012TransmissionLocalDateNTime);
            }
        }

        public string DE_013DateLocalTrans
        {
            get { return m_DE_013DateLocalTrans; }
            set 
            { 
                m_DE_013DateLocalTrans = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_013DateLocalTrans, (int)DESize.ds_013DateLocalTrans, BitNum.bn_013DateLocalTrans);
            }
        }

        public string DE_014ExpirationDate
        {
            get { return (m_DE_014ExpirationDate); }
            set
            {
                // note: value expects to be in this format: MMYY
                //       processor expects to be in this format: YYMM
                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(value, (int)DESize.ds_014ExpirationDate, BitNum.bn_014ExpirationDate);

                if (DataElement.bValidData)
                    m_DE_014ExpirationDate = value.Substring(2, 2) + value.Substring(0, 2);
            }
        }

        public string DE_015UnknownBit15
        {
            get { return (m_DE_015UnknownBit15); }
            set
            {
                m_DE_015UnknownBit15 = value;
            }
        }

        public string DE_016UnknownBit16
        {
            get { return (m_DE_016UnknownBit16); }
            set
            {
                m_DE_016UnknownBit16 = value;
            }
        }

        public string DE_017UnknownBit17
        {
            get { return (m_DE_017UnknownBit17); }
            set
            {
                m_DE_017UnknownBit17 = value;
            }
        } 

        public string DE_018MerchantType
        {
            get { return (m_DE_018MerchantType); }
            set
            {
                m_DE_018MerchantType = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_018MerchantType, (int)DESize.ds_018MerchantType, BitNum.bn_018MerchantType);
            }
        }

        public string DE_019UnknownBit19
        {
            get { return (m_DE_019UnknownBit19); }
            set
            {
                m_DE_019UnknownBit19 = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_019UnknownBit19, (int)DESize.ds_019UnknownBit19, BitNum.bn_019UnknownBit19);
            }
        }

        public string DE_020UnknownBit20
        {
            get { return (m_DE_020UnknownBit20); }
            set
            {
                m_DE_020UnknownBit20 = value;
            }
        }

        public string DE_021UnknownBit21
        {
            get { return (m_DE_021UnknownBit21); }
            set
            {
                m_DE_021UnknownBit21 = value;
            }
        } 

        public string DE_022POSEntryMode
        {
            get { return (m_DE_022POSEntryMode); }
            set
            {
                // (int)DESize.ds_022POSEntryMode - 1 
                // the actual length is 3 but we add + 1 to make complete 2 byte BCD.

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(value, (int)DESize.ds_022POSEntryMode - 1, BitNum.bn_022POSEntryMode);

                if (DataElement.bValidData)
                    m_DE_022POSEntryMode = value.PadLeft(4, '0');
            }
        }

        public string DE_023CardSequenceNumber
        {
            get { return (m_DE_023CardSequenceNumber); }
            set
            {
                // (int)DESize.ds_023CardSequenceNumber - 1 
                // the actual length is 3 but we add + 1 to make complete 2 byte BCD.

                m_DE_023CardSequenceNumber = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_023CardSequenceNumber, (int)DESize.ds_023CardSequenceNumber - 1, BitNum.bn_023CardSequenceNumber);

                if (DataElement.bValidData)
                    m_DE_023CardSequenceNumber = value.PadLeft(4, '0');
            }
        }

        public string DE_024NetworkIntID
        {
            get { return (m_DE_024NetworkIntID); }
            set
            {
                // (int)DESize.ds_024NetworkIntID - 1 
                // the actual length is 3 but we add + 1 to make complete 2 byte BCD.

                m_DE_024NetworkIntID = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_024NetworkIntID, (int)DESize.ds_024NetworkIntID - 1, BitNum.bn_024NetworkIntID);

                if (DataElement.bValidData)
                    m_DE_024NetworkIntID = value.PadLeft(4, '0');
            }
        } 

        public string DE_025POSConditionCode
        {
            get { return (m_DE_025POSConditionCode); }
            set
            {
                m_DE_025POSConditionCode = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_025POSConditionCode, (int)DESize.ds_025POSConditionCode, BitNum.bn_025POSConditionCode);
            }
        }

        public string DE_026UnknownBit26
        {
            get { return (m_DE_026UnknownBit26); }
            set
            {
                m_DE_026UnknownBit26 = value;
            }
        }

        public string DE_027UnknownBit27
        {
            get { return (m_DE_027UnknownBit27); }
            set
            {
                m_DE_027UnknownBit27 = value;
            }
        }

        public string DE_028UnknownBit28
        {
            get { return (m_DE_028UnknownBit28); }
            set
            {
                m_DE_028UnknownBit28 = value;
            }
        }

        public string DE_029UnknownBit29
        {
            get { return (m_DE_029UnknownBit29); }
            set
            {
                m_DE_029UnknownBit29 = value;
            }
        }

        public string DE_030UnknownBit30
        {
            get { return (m_DE_030UnknownBit30); }
            set
            {
                m_DE_030UnknownBit30 = value;
            }
        }

        public VarDataElement DE_031AcquirerReferenceData
        {
            get { return (m_DE_031AcquirerReferenceData); }
            internal set
            {
                m_DE_031AcquirerReferenceData = value;                

                m_Nashvilleutil.ValidateAlphaNumericVARField(m_DE_031AcquirerReferenceData.Name, (int)DESize.ds_031AcquirerReferenceData, BitNum.bn_031AcquirerReferenceData);
                
                if (DataElement.bValidData)
                    m_DE_031AcquirerReferenceData.Size = SetLL_VarDataSize(m_DE_031AcquirerReferenceData.Name);                
            }
        }

        public string DE_031AcquirerReferenceDataStr
        {
            get { return (m_DE_031AcquirerReferenceData.Name); }
            set { DE_031AcquirerReferenceData = SetVarDataElement(value, ""); }
        }

        public VarDataElement DE_032AcquiringID
        {
            get { return (m_DE_032AcquiringID); }
            internal set
            {
                m_DE_032AcquiringID = value;

                bool isvalid = false;

                if (m_Nashvilleutil.IsNumeric(m_DE_032AcquiringID.Name) && m_Nashvilleutil.IsValidVARLength(m_DE_032AcquiringID.Name, (int)DESize.ds_032AcquiringID))
                    isvalid = true;
                else
                    NashvilleLogger.LogInputDatatError(BitNum.bn_032AcquiringID, m_DE_032AcquiringID.Name, NashvilleConstant.errField);

                if (bValidData)		//If bValidData is already false, maintain its state
                    bValidData = isvalid;

                if (bValidData)
                    m_DE_032AcquiringID.Size = SetLL_VarDataSize(m_DE_032AcquiringID.Name);
            }
        }

        public string DE_032AcquiringIDStr
        {
            get { return (m_DE_032AcquiringID.Name); }
            set { DE_032AcquiringID = SetVarDataElement(value, ""); }
        }

        public string DE_033UnknownBit33
        {
            get { return (m_DE_033UnknownBit33); }
            set
            {
                m_DE_033UnknownBit33 = value;
            }
        }

        public string DE_034UnknownBit34
        {
            get { return (m_DE_034UnknownBit34); }
            set
            {
                m_DE_034UnknownBit34 = value;
            }
        }

        public VarDataElement DE_035Track2Data
        {
            get { return (m_DE_035Track2Data); }
            set
            {
                m_DE_035Track2Data = value;

                if (!bResponse)
                {
                    //m_Nashvilleutil.ValidateAlphaNumericVARField(m_DE_035Track2Data.Name, (int)DESize.ds_035Track2Data, BitNum.bn_035Track2Data);

                    if (bValidData)
                        m_DE_035Track2Data.Size = SetLL_VarDataSize(m_DE_035Track2Data.Name);

                    if (m_DE_035Track2Data.Name.Length % 2 == 1)
                        m_DE_035Track2Data.Name = m_DE_035Track2Data.Name.PadRight(m_DE_035Track2Data.Name.Length + 1, '0');
                }
            }
        }

        public string DE_035Track2DataStr
        {
            get { return (m_DE_035Track2Data.Name); }
            set { DE_035Track2Data = SetVarDataElement(value, ""); }
        }

        public string DE_036UnknownBit36
        {
            get { return (m_DE_036UnknownBit36); }
            set
            {
                m_DE_036UnknownBit36 = value;
            }
        }

        public string DE_037RetrievalRefNum
        {
            get { return (m_DE_037RetrievalRefNum); }
            set
            {
                //m_DE_037RetrievalRefNum = (DE_007TransmissionDateNTimeDT.ToString("yy").Substring(1, 1) + String.Format("{0,3:000}", DE_007TransmissionDateNTimeDT.DayOfYear) + DE_007TransmissionDateNTimeDT.ToString("ss") + value).PadLeft(12, '0');
                m_DE_037RetrievalRefNum = value.PadLeft(12, ' ');
                 
                if (!bResponse)
                    m_Nashvilleutil.ValidateAlphaNumericField(m_DE_037RetrievalRefNum, (int)DESize.ds_037RetrievalRefNum, BitNum.bn_037RetrievalRefNum);
            }
        }

        public string DE_038AuthCode
        {
            get { return (m_DE_038AuthCode); }
            set
            {
                m_DE_038AuthCode = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateAlphaNumericField(m_DE_038AuthCode, (int)DESize.ds_038AuthCode, BitNum.bn_038AuthCode);
            }
        }

        public string DE_039ResponseCode
        {
            get { return (m_DE_039ResponseCode); }
            set
            {
                m_DE_039ResponseCode = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateAlphaNumericField(m_DE_039ResponseCode, (int)DESize.ds_039ResponseCode, BitNum.bn_039ResponseCode);
            }
        }

        public string DE_040UnknownBit40
        {
            get { return (m_DE_040UnknownBit40); }
            set
            {
                m_DE_040UnknownBit40 = value;
            }
        }

        public string DE_041CardAcceptorTerminalID
        {
            get { return (m_DE_041CardAcceptorTerminalID); }
            set
            {
                m_DE_041CardAcceptorTerminalID = value.PadLeft(8, '0');

                if (!bResponse)
                    m_Nashvilleutil.ValidateAlphaNumericField(m_DE_041CardAcceptorTerminalID, (int)DESize.ds_041CardAcceptorTerminalID, BitNum.bn_041CardAcceptorTerminalID);
            }
        }

        public string DE_042CardAcceptorMerchantID
        {
            get { return (m_DE_042CardAcceptorMerchantID); }
            set
            {
                m_DE_042CardAcceptorMerchantID = value.PadLeft(15, '0'); ;

                if (!bResponse)
                    m_Nashvilleutil.ValidateAlphaNumericField(m_DE_042CardAcceptorMerchantID, (int)DESize.ds_042CardAcceptorMerchantID, BitNum.bn_042CardAcceptorMerchantID);
            }
        }

        public string DE_043CardAcceptorNameNLoc
        {
            get { return (m_DE_043CardAcceptorNameNLoc); }
            set
            {
                m_DE_043CardAcceptorNameNLoc = value;

                if (!bResponse)
                   m_Nashvilleutil.ValidateAlphaNumericField(m_DE_043CardAcceptorNameNLoc, (int)DESize.ds_043CardAcceptorNameNLoc, BitNum.bn_043CardAcceptorNameNLoc);
            }
        }

        public string DE_043CardAcceptorNameNLocWithSpace
        {
            get { return (m_DE_043CardAcceptorNameNLoc); }
            set
            {
                m_DE_043CardAcceptorNameNLoc = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateAlphaNumericFieldWithSpace(m_DE_043CardAcceptorNameNLoc, (int)DESize.ds_043CardAcceptorNameNLoc, BitNum.bn_043CardAcceptorNameNLoc);
            }
        }
               
        public VarDataElement DE_044AdditionalResponseData
        {
            get { return (m_DE_044AdditionalResponseData); }
            internal set
            {
                m_DE_044AdditionalResponseData = value;

                if (!bResponse)
                {
                    m_Nashvilleutil.ValidateAlphaNumericVARField(m_DE_044AdditionalResponseData.Name, (int)DESize.ds_044AdditionalResponseData, BitNum.bn_044AdditionalResponseData);

                    if (bValidData)
                        m_DE_044AdditionalResponseData.Size = SetLL_VarDataSize(m_DE_044AdditionalResponseData.Name);
                }
            }
        }

        public string DE_044AdditionalResponseDataStr
        {
            get { return (m_DE_044AdditionalResponseData.Name); }
            set { DE_044AdditionalResponseData = SetVarDataElement(value, ""); }
        }

        public VarDataElement DE_045Track1Data
        {
            get { return (m_DE_045Track1Data); }
            set
            {
                m_DE_045Track1Data = value;

                if (!bResponse)
                {
                    m_Nashvilleutil.ValidateAlphaNumericVARField(m_DE_045Track1Data.Name, (int)DESize.ds_045Track1Data, BitNum.bn_045Track1Data);

                    if (bValidData)
                        m_DE_045Track1Data.Size = SetLL_VarDataSize(m_DE_045Track1Data.Name);
                }
            }
        }

        public string DE_045Track1DataStr
        {
            get { return (m_DE_045Track1Data.Name); }
            set { DE_045Track1Data = SetVarDataElement(value, ""); }
        }

        public string DE_046UnknownBit46
        {
            get { return (m_DE_046UnknownBit46); }
            set
            {
                m_DE_046UnknownBit46 = value;
            }
        }

        public string DE_047UnknownBit47
        {
            get { return (m_DE_047UnknownBit47); }
            set
            {
                m_DE_047UnknownBit47 = value;
            }
        }

        public VarDataElement DE_048AdditionalPrivateData
        {
            get { return (m_DE_048AdditionalPrivateData); }
            internal set
            {
                m_DE_048AdditionalPrivateData = value;

                if (!bResponse)
                {
                    m_DE_048AdditionalPrivateData.Name = m_Nashvilleutil.MakeIntoAlphaNumericPeriodSpace(value.Name);
                    m_Nashvilleutil.ValidateAlphaNumericVARField2(m_DE_048AdditionalPrivateData.Name, (int)DESize.ds_048AdditionalPrivateData, BitNum.bn_048AdditionalPrivateData);
                }
                    

                if (bValidData)
                    m_DE_048AdditionalPrivateData.Size = SetLLL_VarDataSize(m_DE_048AdditionalPrivateData.Name);
            }
        }

        public string SetAVSField_DE_048AdditionalPrivateData(string address, string zipCode)
        {
            zipCode = zipCode.Replace("-", "");

            if (zipCode.Length > 9)
                zipCode = zipCode.Substring(0, 9);

            if (address.Length > 20)
                address = address.Substring(0, 20);

            return "99" + zipCode.PadRight(9, ' ') + address.PadRight(20, ' ');
        }

        public string DE_049TransCurrencyCode
        {
            get { return (m_DE_049TransCurrencyCode); }
            set
            {
                // (int)DESize.ds_049TransCurrencyCode - 1 
                // the actual length is 3 but we add + 1 to make complete 2 byte BCD.

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(value, (int)DESize.ds_049TransCurrencyCode - 1, BitNum.bn_049TransCurrencyCode);

                if (DataElement.bValidData)
                    m_DE_049TransCurrencyCode = value.PadLeft(4, '0');
                }
        }

        public string DE_050UnknownBit50
        {
            get { return (m_DE_050UnknownBit50); }
            set
            {
                m_DE_050UnknownBit50 = value;
            }
        }

        public string DE_051UnknownBit51
        {
            get { return (m_DE_051UnknownBit51); }
            set
            {
                m_DE_051UnknownBit51 = value;
            }
        }

        public string DE_052PINData
        {
            get { return (m_DE_052PINData); }
            set
            {
                m_DE_052PINData = value;                
            }
        }

        public string DE_053UnknownBit53
        {
            get { return (m_DE_053UnknownBit53); }
            set
            {
                m_DE_053UnknownBit53 = value;
            }
        }

        public VarDataElement DE_054AdditionalAmts
        {
            get { return (m_DE_054AdditionalAmts); }
            internal set
            {
                m_DE_054AdditionalAmts = value;

                if (!bResponse)
                {
                    m_Nashvilleutil.ValidateNumericField(m_DE_054AdditionalAmts.Name, (int)DESize.ds_054AdditionalAmt, BitNum.bn_054AdditionalAmt);

                    if (bValidData)
                        m_DE_054AdditionalAmts.Size = SetLL_VarDataSize(m_DE_054AdditionalAmts.Name);
                }
            }
        }

        public string DE_054AdditionalAmtsStr
        {
            get { return (m_DE_054AdditionalAmts.Name); }
            set { DE_054AdditionalAmts = SetVarDataElement(value, ""); }
        }

        public VarDataElement DE_055EMVData
        {
            get { return (m_DE_055EMVData); }
            internal set
            {
                m_DE_055EMVData = value;

                if (!bResponse)
                {
                    m_Nashvilleutil.ValidateNumericField(m_DE_055EMVData.Name, (int)DESize.ds_055EMVData, BitNum.bn_055EMVData);

                    if (bValidData)
                        m_DE_055EMVData.Size = SetLLL_VarDataSize(m_DE_055EMVData.Name);
                }
            }
        }

        public string DE_055EMVDataStr
        {
            get { return (m_DE_002PrimaryAccountNum.Name); }
            set { DE_055EMVData = SetVarDataElement(value, ""); }
        }

        public string DE_056UnknownBit56
        {
            get { return (m_DE_056UnknownBit56); }
            set
            {
                m_DE_056UnknownBit56 = value;
            }
        }

        public string DE_057UnknownBit57
        {
            get { return (m_DE_057UnknownBit57); }
            set
            {
                m_DE_057UnknownBit57 = value;
            }
        }

        public string DE_058UnknownBit58
        {
            get { return (m_DE_058UnknownBit58); }
            set
            {
                m_DE_058UnknownBit58 = value;
            }
        }

        public VarDataElement DE_059MerchantZipCode
        {
            get { return (m_DE_059MerchantZipCode); }
            set
            {
                m_DE_059MerchantZipCode.Name = value.Name.Replace("-", "").PadRight(9, '0');                

                if (!bResponse)
                {
                    m_Nashvilleutil.ValidateNumericField(m_DE_059MerchantZipCode.Name, (int)DESize.ds_059MerchantZipCode, BitNum.bn_059MerchantZipCode);

                    if (bValidData)
                        m_DE_059MerchantZipCode.Size = SetLL_VarDataSize(m_DE_059MerchantZipCode.Name);
                }
            }
        }

        public string DE_059MerchantZipCodeStr
        {
            get { return (m_DE_059MerchantZipCode.Name); }
            set { DE_059MerchantZipCode = SetVarDataElement(value, ""); }
        }

        public string DE_060AdditionalPOSInfo
        {
            get { return (m_DE_060AdditionalPOSInfo); }
            set
            {
                m_DE_060AdditionalPOSInfo = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_060AdditionalPOSInfo, (int)DESize.ds_060AdditionalPOSInfo, BitNum.bn_060AdditionalPOSInfo);
            }
        }

        public string DE_061UnknownBit61
        {
            get { return (m_DE_061UnknownBit61); }
            set
            {
                m_DE_061UnknownBit61 = value;
            }
        }

        public string DE_062AdditionalPrivateData
        {
            get { return (m_DE_062AdditionalPrivateData); }
            set
            {
                m_DE_062AdditionalPrivateData = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateAlphaNumericField(m_DE_062AdditionalPrivateData, (int)DESize.ds_062AdditionalPrivateData, BitNum.bn_062AdditionalPrivateData);
            }
        }

        public byte[] DE_063AdditionalPrivateData
        {
            get { return (m_DE_063AdditionalPrivateData); }
            set
            {
                m_DE_063AdditionalPrivateData = value;

                //if (!bResponse)
                //    m_Nashvilleutil.ValidateAlphaNumericVARField2(m_DE_063AdditionalPrivateData.Name, (int)DESize.ds_063AdditionalPrivateData, BitNum.bn_063AdditionalPrivateData);

                //if (bValidData)
                //    m_DE_063AdditionalPrivateData.Size = SetLLL_VarDataSize(m_DE_063AdditionalPrivateData.Name);
            }
        }

        public string DE_064UnknownBit64
        {
            get { return (m_DE_064UnknownBit64); }
            set
            {
                m_DE_064UnknownBit64 = value;
            }
        }

        public string DE_065nknownBit65
        {
            get { return (m_DE_065nknownBit65); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_065nknownBit65 = value;
            }
        }

        public string DE_066UnknownBit66
        {
            get { return (m_DE_066UnknownBit66); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_066UnknownBit66 = value;
            }
        }

        public string DE_067UnknownBit67
        {
            get { return (m_DE_067UnknownBit67); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_067UnknownBit67 = value;
            }
        }

        public string DE_068UnknownBit68
        {
            get { return (m_DE_068UnknownBit68); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_068UnknownBit68 = value;
            }
        }

        public string DE_069UnknownBit69
        {
            get { return (m_DE_069UnknownBit69); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_069UnknownBit69 = value;
            }
        }

        public string DE_070NetworkManagementInfoCode	
        {
            get { return (m_DE_070NetworkManaementInfoCode); }
            set
            {
                DataElement.bSecondaryBitMap = true;                

                m_DE_070NetworkManaementInfoCode = value;

                // (int)DESize.ds_070NetworkManagementInfoCode - 1 
                // the actual length is 3 but we add + 1 to make complete 2 byte BCD.

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_070NetworkManaementInfoCode, (int)DESize.ds_070NetworkManagementInfoCode - 1, BitNum.bn_070NetworkManagementInfoCode);

                if (DataElement.bValidData)
                    m_DE_070NetworkManaementInfoCode = value.PadLeft(4, '0');
            }
        }

        public string DE_071UnknownBit71
        {
            get { return (m_DE_071UnknownBit71); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_071UnknownBit71 = value;
            }
        }

        public string DE_072UnknownBit72
        {
            get { return (m_DE_072UnknownBit72); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_072UnknownBit72 = value;
            }
        }

        public string DE_073UnknownBit73
        {
            get { return (m_DE_073UnknownBit73); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_073UnknownBit73 = value;
            }
        }

        public string DE_074UnknownBit74
        {
            get { return (m_DE_074UnknownBit74); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_074UnknownBit74 = value;
            }
        }

        public string DE_075UnknownBit75
        {
            get { return (m_DE_075UnknownBit75); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_075UnknownBit75 = value;
            }
        }

        public string DE_076UnknownBit76
        {
            get { return (m_DE_076UnknownBit76); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_076UnknownBit76 = value;
            }
        }

        public string DE_077UnknownBit77
        {
            get { return (m_DE_077UnknownBit77); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_077UnknownBit77 = value;
            }
        }

        public string DE_078UnknownBit78
        {
            get { return (m_DE_078UnknownBit78); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_078UnknownBit78 = value;
            }
        }

        public string DE_079UnknownBit79
        {
            get { return (m_DE_079UnknownBit79); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_079UnknownBit79 = value;
            }
        }

        public string DE_080UnknownBit80
        {
            get { return (m_DE_080UnknownBit80); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_080UnknownBit80 = value;
            }
        }

        public string DE_081UnknownBit81
        {
            get { return (m_DE_081UnknownBit81); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_081UnknownBit81 = value;
            }
        }

        public string DE_082UnknownBit82
        {
            get { return (m_DE_082UnknownBit82); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_082UnknownBit82 = value;
            }
        }

        public string DE_083UnknownBit83
        {
            get { return (m_DE_083UnknownBit83); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_083UnknownBit83 = value;
            }
        }

        public string DE_084UnknownBit84
        {
            get { return (m_DE_084UnknownBit84); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_084UnknownBit84 = value;
            }
        }

        public string DE_085UnknownBit85
        {
            get { return (m_DE_085UnknownBit85); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_085UnknownBit85 = value;
            }
        }

        public string DE_086UnknownBit86
        {
            get { return (m_DE_086UnknownBit86); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_086UnknownBit86 = value;
            }
        }

        public string DE_087UnknownBit87
        {
            get { return (m_DE_087UnknownBit87); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_087UnknownBit87 = value;
            }
        }

        public string DE_088UnknownBit88
        {
            get { return (m_DE_088UnknownBit88); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_088UnknownBit88 = value;
            }
        }

        public string DE_089UnknownBit89
        {
            get { return (m_DE_089UnknownBit89); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_089UnknownBit89 = value;
            }
        }

        public string DE_090UnknownBit90
        {
            get { return (m_DE_090UnknownBit90); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_090UnknownBit90 = value;                
            }
        }

        public string DE_091UnknownBit91
        {
            get { return (m_DE_091UnknownBit91); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_091UnknownBit91 = value;
            }
        }

        public string DE_092UnknownBit92
        {
            get { return (m_DE_092UnknownBit92); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_092UnknownBit92 = value;
            }
        }

        public string DE_093ResponseIndicator
        {
            get { return (m_DE_093ResponseIndicator); }
            set
            {
                DataElement.bSecondaryBitMap = true;

                m_DE_093ResponseIndicator = value;

                if (!bResponse)
                    m_Nashvilleutil.ValidateNumericField(m_DE_093ResponseIndicator, (int)DESize.ds_093ResponseIndicator, BitNum.bn_093ResponseIndicator);
            }
        }

        public string DE_094UnknownBit94
        {
            get { return (m_DE_094UnknownBit94); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_094UnknownBit94 = value;
            }
        }

        public string DE_095UnknownBit95
        {
            get { return (m_DE_095UnknownBit95); }
            set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_095UnknownBit95 = value;
            }
        }

        public VarDataElement DE_096KeyManagementData
        {
            get { return (m_DE_096KeyManagementData); }
            internal set
            {
                DataElement.bSecondaryBitMap = true;
                m_DE_096KeyManagementData = value;
            }
        }

        public string DE_096KeyManagementDataStr
        {
            get { return (m_DE_096KeyManagementData.Name); }
            set 
            {
                DataElement.bSecondaryBitMap = true;

                DE_096KeyManagementData = SetVarDataElement(value, ""); 
            }
        }

        public string DE_097UnknownBit97
        {
            get { return (m_DE_097UnknownBit97); }
            set
            {
                DataElement.bSecondaryBitMap = true;

                m_DE_097UnknownBit97 = value;
            }
        }

        public string DE_098UnknownBit98
        {
            get { return (m_DE_098UnknownBit98); }
            set
            {
                DataElement.bSecondaryBitMap = true;

                m_DE_098UnknownBit98 = value;
            }
        }

        public string DE_099UnknownBit99
        {
            get { return (m_DE_099UnknownBit99); }
            set
            {
                DataElement.bSecondaryBitMap = true;

                m_DE_099UnknownBit99 = value;
            }
        }

        public VarDataElement DE_100ReceivingInstIDCode
        {
            get { return (m_DE_100ReceivingInstIDCode); }
            set
            {
                DataElement.bSecondaryBitMap = true;

                m_DE_100ReceivingInstIDCode = value;
            }
        }

        public string DE_100ReceivingInstIDCodeStr
        {
            get { return (m_DE_100ReceivingInstIDCode.Name); }
            set 
            {
                DataElement.bSecondaryBitMap = true;

                DE_100ReceivingInstIDCode = SetVarDataElement(value, ""); 
            }
        }

        public string DE_101UnknownBit101
        {
            get { return (m_DE_101UnknownBit101); }
            set
            {
                m_DE_101UnknownBit101 = value;
            }
        }

        public string DE_102UnknownBit102
        {
            get { return (m_DE_102UnknownBit102); }
            set
            {
                m_DE_102UnknownBit102 = value;
            }
        }

        public string DE_103UnknownBit103
        {
            get { return (m_DE_103UnknownBit103); }
            set
            {
                m_DE_103UnknownBit103 = value;
            }
        }

        public string DE_104UnknownBit104
        {
            get { return (m_DE_104UnknownBit104); }
            set
            {
                m_DE_104UnknownBit104 = value;
            }
        }

        public string DE_105UnknownBit105
        {
            get { return (m_DE_105UnknownBit105); }
            set
            {
                m_DE_105UnknownBit105 = value;
            }
        }

        public string DE_106UnknownBit106
        {
            get { return (m_DE_106UnknownBit106); }
            set { m_DE_106UnknownBit106 = value; }
        }

        public string DE_107UnknownBit107
        {
            get { return (m_DE_107UnknownBit107); }
            set { m_DE_107UnknownBit107 = value;  }
        }

        public string DE_108UnknownBit108
        {
            get { return (m_DE_108UnknownBit108); }
            set
            {
                m_DE_108UnknownBit108 = value;      
            }
        }

        public string DE_109UnknownBit109
        {
            get { return (m_DE_109UnknownBit109); }
            set { m_DE_109UnknownBit109 = value; }
        }

        public string DE_110UnknownBit110
        {
            get { return (m_DE_110UnknownBit110); }
            set { m_DE_110UnknownBit110 = value; }
        }

        public string DE_111UnknownBit111
        {
            get { return (m_DE_111UnknownBit111); }
            set { m_DE_111UnknownBit111 = value; }
        }

        public string DE_112UnknownBit112
        {
            get { return (m_DE_112UnknownBit112); }
            set { m_DE_112UnknownBit112 = value; }
        }

        public string DE_113UnknownBit113
        {
            get { return (m_DE_113UnknownBit113); }
            set { m_DE_113UnknownBit113 = value; }
        }

        public string DE_114UnknownBit114
        {
            get { return (m_DE_114UnknownBit114); }
            set { m_DE_114UnknownBit114 = value; }
        }

        public string DE_115UnknownBit115
        {
            get { return (m_DE_115UnknownBit115); }
            set { m_DE_115UnknownBit115 = value; }
        }

        public string DE_116UnknownBit116
        {
            get { return (m_DE_116UnknownBit116); }
            set { m_DE_116UnknownBit116 = value; }
        }

        public string DE_117UnknownBit117
        {
            get { return (m_DE_117UnknownBit117); }
            set { m_DE_117UnknownBit117 = value; }
        }

        public string DE_118UnknownBit118
        {
            get { return (m_DE_118UnknownBit118); }
            set { m_DE_118UnknownBit118 = value; }
        }

        public string DE_119UnknownBit119
        {
            get { return (m_DE_119UnknownBit119); }
            set { m_DE_119UnknownBit119 = value; }
        }

        public string DE_120UnknownBit120
        {
            get { return (m_DE_120UnknownBit120); }
            set { m_DE_120UnknownBit120 = value; }
        }

        public string DE_121UnknownBit121
        {
            get { return (m_DE_121UnknownBit121); }
            set { m_DE_121UnknownBit121 = value; }
        }

        public string DE_122UnknownBit122
        {
            get { return (m_DE_122UnknownBit122); }
            set { m_DE_122UnknownBit122 = value; }
        }

        public string DE_123UnknownBit123
        {
            get { return (m_DE_123UnknownBit123); }
            set { m_DE_123UnknownBit123 = value; }
        }

        public string DE_124UnknownBit124
        {
            get { return (m_DE_124UnknownBit124); }
            set { m_DE_124UnknownBit124 = value; }
        }

        public string DE_125UnknownBit125
        {
            get { return (m_DE_125UnknownBit125); }
            set { m_DE_125UnknownBit125 = value; }
        }

        public string DE_126UnknownBit126
        {
            get { return (m_DE_126UnknownBit126); }
            set { m_DE_126UnknownBit126 = value; }
        }

        public string DE_127UnknownBit127
        {
            get { return (m_DE_127UnknownBit127); }
            set { m_DE_127UnknownBit127 = value;  }
        }

        public string DE_128UnknownBit128
        {
            get { return (m_DE_128UnknownBit128); }
            set { m_DE_128UnknownBit128 = value; }
        }

        public string DE_063Table14Data
        {
            get { return (m_DE_063Table14Data); }
            set { m_DE_063Table14Data = value; }
        }

        public string DE_063Table22Data
        {
            get { return (m_DE_063Table22Data); }
            set { m_DE_063Table22Data = value; }
        }

        public string DE_063Table49Data
        {
            get { return (m_DE_063Table49Data); }
            set { m_DE_063Table49Data = value; }
        }

        public string DE_063Table55Data
        {
            get { return (m_DE_063Table55Data); }
            set { m_DE_063Table55Data = value; }
        }

        public string DE_063Table60Data
        {
            get { return (m_DE_063Table60Data); }
            set { m_DE_063Table60Data = value; }
        }

        public string DE_063TableDSData
        {
            get { return (m_DE_063TableDSData); }
            set { m_DE_063TableDSData = value; }
        }

        public string DE_063TableVIData
        {
            get { return (m_DE_063TableVIData); }
            set { m_DE_063TableVIData = value; }
        }

        /// <summary>
        /// DM-3762 Emanuel
        /// </summary>
        public string DE_063TableMCData
        {
            get { return (m_DE_063TableMCData); }
            set { m_DE_063TableMCData = value; }
        }

        public VarDataElement InitalizeVarDEStruct()
        {
            VarDataElement vDataElement;

            vDataElement.Name = string.Empty;
            vDataElement.Size = string.Empty;

            return vDataElement;
        }
           
        public VarDataElement SetVarDataElement(string strVal, string size)
        {
            VarDataElement varDEObj;

            varDEObj.Name = strVal;
            varDEObj.Size = size;

            return varDEObj;
        }

        public string InitialMessageType
        {
            get { return (m_InitialMessageType); }
            set { m_InitialMessageType = value; }
        }

        #endregion

        #region " Variable Data Element Set Length "
        public string SetLL_VarDataSize(string strVal)
        {
            return (String.Format("{0," + (int)Format.LLVAR + ":00}", strVal.Length));
        }

        public string SetLLL_VarDataSize(string strVal)
        {
            return (String.Format("{0," + (int)Format.LLLVAR + ":0000}", strVal.Length));
        }      
        #endregion
    }
}
