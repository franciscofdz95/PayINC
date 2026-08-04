using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Records;
using Tsys.Sierra1081.Records.ODG;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records
{
    public class DetailRecord : BaseRecord
    {
        private SettlementTransactionCode _TransactionCode;
        private IOptionalDataGroup [] _ODGroups = new IOptionalDataGroup [48];
        private List<OptDataGroupMap> _ODGMaps = new List<OptDataGroupMap>(8);
        private bool _IsLevel3 = false;

        public DetailRecord(SettlementTransactionCode trtype,bool isL3)
            : base(TsysValidator.RF_DETAIL_RECORD, 26)
        {
            if (isL3)
                this.SetField(1, "5");
            else
                this.SetField(1, "1");      // Single Batch

            this.SetField(2, ".");
            this.SetField(3, "Z");
            this.SetField(5, DetailRecord.GetTransactionCode(trtype));

            this._TransactionCode = trtype;
            this._IsLevel3 = isL3;

            //switch (this._MerchantApp.Classification)
            //{
            //    case "00":  // RETAIL

            //        this.SetField(4, "DP@@@");  // includes ODG 02,23 (23 will include 38)
            //        this.SetField(5, "54");
            //        this._TransactionCode = TransactionCode.TC_54;

            //        break;
            //    case "08":  // MOTO
            //        this.SetField(4, "DP@`D");  // includes ODG 03,12,23,38
            //        this.SetField(5, "56");
            //        this._TransactionCode = TransactionCode.TC_56;
            //        break;
            //    default:    // ECOMMERCE
            //        this.SetField(4, "DP@`D");  // includes ODG 03,12,23,38  // optional data groups 01 - 24  (note: 23: map for odg 25-48; 24: reserved)
            //        this.SetField(5, "56");
            //        this._TransactionCode = TransactionCode.TC_56;
            //        break;
            //}

            //if (this._TransTypeID == TransTypeID.CCReturn)
            //{
            //    this.SetField(5, "CR");
            //    this._TransactionCode = TransactionCode.TC_CR;
            //}

            this.InitODGMap();
        }

        public SettlementTransactionCode TransactionCode
        {
            get
            {
                return this._TransactionCode;
            }
        }

        #region Detail Record Fields

        /// <summary>
        /// Default - Read Only: K
        /// </summary>
        public string DR_00RecordFormat
        {
            get { return this.GetField(0); }
        }

        /// <summary>
        /// Default: 1 (Single Batch)
        /// The TSYS Acquiring Solutions data capture system allows the user the option of settling
        /// single or multiple batches per connection. Table 4.10 provides a listing of currently supported
        /// Application Types. Please reference EIS 1052 for a detailed description of the communication
        /// protocol differences dictated by each application type option.
        /// </summary>
        public string DR_01ApplicationType
        {
            get { return this.GetField(1); }
            set { this.SetField(1, value); }
        }

        /// <summary>
        /// Default - Read Only: .
        /// </summary>
        public string DR_02MessageDelimiter
        {
            get { return this.GetField(2); }
        }

        /// <summary>
        /// Default - Read Only: Z
        /// </summary>
        public string DR_03X25RoutingID
        {
            get { return this.GetField(3); }
        }

        /// <summary>
        /// Default: D@@'D
        /// </summary>
        public string DR_04RecordType
        {
            get { return this.GetField(4); }
            set { this.SetField(4, value); }
        }

        /// <summary>
        /// Default: 56 CNP
        /// Valid Values: 56 (CNP) | CR (CREDIT/REFUND)
        /// This field contains a two-character Transaction Code used to identify the transaction type
        /// being settled (see Table 3.4 for record format). This field must contain one of the values
        /// defined in Table 4.60.
        /// </summary>
        public string DR_05TransactionCode
        {
            get { return this.GetField(5); }
            set { this.SetField(5, value); }
        }

        /// <summary>
        /// Default - (Read Only): N.
        /// This field contains a one-character code specifying the method used to authenticate the
        /// identity of the cardholder for the transaction being settled (see Table 3.4 for record format).        
        /// </summary>
        public string DR_06CardholderIdentificationCode
        {
            get { return this.GetField(6); }
            set { this.SetField(6, value); }
        }

        /// <summary>
        /// Default: @ Manually keyed, No Track Reading capability
        /// This field contains a one-character code specifying the method used to obtain the cardholder
        /// account number (see Table 3.4 for record format).
        /// </summary>
        public string DR_07AccountDataSourceCode
        {
            get { return this.GetField(7); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "AccountDataSourceCode");
                    return;
                }

                if (value.Length != 1)
                {
                    this.AddError(RecordFormat.DR, ErrorType.LENGTH, "AccountDataSourceCode");
                    return;
                }

                this.SetField(7, value);
            }
        }

        /// <summary>
        /// This field contains the Cardholder Account Number (see Table 3.4 for record format). This
        /// field entry must be left-justified and space-filled to 22 positions. This field must contain a
        /// minimum of five characters.
        /// </summary>
        public string DR_08CardholderAccountNumber
        {
            get { return this.GetField(8); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "CardholderAccountNumber");
                    return;
                }

                string cardnumber = value;

                if (cardnumber.Length > 22)
                    cardnumber = cardnumber.Substring(0, 22);

                if (cardnumber.Length < 22)
                    cardnumber = cardnumber.PadRight(22, SPACEC);

                this.SetField(8, cardnumber);
            }
        }

        /// <summary>
        /// Default: Authorization: N (should be the same as the ACI in the authorization request); Credit - Y
        /// This field contains a one-character Requested Authorization Characteristics Indicator (see
        /// Table 3.4 for record format). This indicator provides additional information as to the
        /// capabilities of the POS device. If the transaction being settled was authorized online, this field
        /// must contain the value used in that authorization request. If the transaction is a Credit or was
        /// otherwise processed offline, this field should be defaulted to a “Y” with the exception of
        /// checks which default to an “N.”
        /// </summary>        
        public string DR_09RequestedACI
        {
            get { return this.GetField(9); }
            set
            {
                if (this._TransactionCode == SettlementTransactionCode.CreditReturn)
                {
                    this.SetField(9, "Y");
                    return;
                }

                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "RequestedACI");
                    return;
                }

                this.SetField(9, value.ToUpper());

                //switch (value.ToUpper())
                //{
                //    case "N":                    
                //        this.SetField(9, value.ToUpper());
                //        break;
                //    default:
                //        this.AddError(RecordFormat.DR, ErrorType.INVALID, "RequestedACI");
                //        break;
                //}
            }
        }

        /// <summary>
        /// Valid Values: Authorization - value returned by response; Credit - space
        /// This field contains a one-character Returned Authorization Characteristics Indicator (see
        /// Table 3.4 for record format). This indicator provides information on conditions or
        /// characteristics of the authorization code. If the transaction being settled was authorized
        /// online, this field must contain the value returned in that authorization response. If the
        /// transaction is a Credit or was otherwise processed offline, this field should be defaulted to a
        /// SPACE.
        /// </summary>   
        public string DR_10ReturnedACI
        {
            get { return this.GetField(10); }
            set
            {
                if (this._TransactionCode == SettlementTransactionCode.CreditReturn)
                {
                    this.SetField(10, SPACE);
                    return;
                }

                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "ReturnedACI");
                    return;
                }

                if (value.Length != 1)
                {
                    this.AddError(RecordFormat.DR, ErrorType.LENGTH, "ReturnedACI");
                    return;
                }

                this.SetField(10, value);
            }
        }

        /// <summary>
        /// Valid Values: Authorization - value returned in response; Credit - 9
        /// This field contains a one-character authorization source code used to provide information on
        /// the source or origin of the authorization code being settled (see Table 3.4 for record format).
        /// If the transaction being settled was network authorized, this field must contain the value
        /// returned in the authorization response. If the transaction is a credit or refund, voice
        /// authorized, or otherwise processed offline, this field must contain one of the values defined in
        /// Table 4.14.
        /// </summary>
        public string DR_11AuthorizationSourceCode
        {
            get { return this.GetField(11); }
            set
            {
                if (this._TransactionCode == SettlementTransactionCode.CreditReturn)
                {
                    this.SetField(11, "9");
                    return;
                }

                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "AuthorizationSourceCode");
                    return;
                }

                if (value.Length != 1)
                {
                    this.AddError(RecordFormat.DR, ErrorType.LENGTH, "AuthorizationSourceCode");
                    return;
                }

                this.SetField(11, value);
            }
        }

        /// <summary>
        /// Valid Values: Last four of the Transaction ID
        /// This field contains a four-character numeric Transaction Sequence number generated by the
        /// POS device for tracking purposes (see Table 3.4 for record format). This field value should
        /// be right-justified and zero-filled. This field must contain the value populated during the
        /// original authorization request.
        /// </summary>
        public string DR_12TransactionSequenceNumber
        {
            get { return this.GetField(12); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "TransactionSequenceNumber");
                    return;
                }

                if (value.Length > 4)
                    value = value.Substring(value.Length - 4);

                this.SetField(12, value.PadLeft(4, ZEROC));
            }
        }

        /// <summary>
        /// Valid Values: Authorization - value returned in response; Credit - space space
        /// This field contains a two-character response code associated with the authorization code
        /// being settled (see Table 3.4 for record format). If the transaction being settled was authorized
        /// online, this field must contain the value returned in that authorization response. If the
        /// transaction is a Credit/Refund or Offline/Voice approval, this field must be defaulted to
        /// spaces.
        /// </summary>
        public string DR_13ResponseCode
        {
            get { return this.GetField(13); }
            set
            {
                if (this._TransactionCode == SettlementTransactionCode.CreditReturn)
                {
                    this.SetField(13, SPACE.PadLeft(2, SPACEC));
                    return;
                }

                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "ResponseCode");
                    return;
                }

                this.SetField(13, value.PadLeft(2,SPACEC));
            }
        }

        /// <summary>
        /// Valid Values: Authorization - value returned in response; Credit - space
        /// This field contains the authorization code obtained from either authorization network or
        /// voice authorization center (see Table 3.4 for record format). This field entry must be left justified
        /// and space-filled to six positions. If the transaction is a credit or refund or other nonapproved
        /// transaction type, this field must be defaulted to spaces.
        /// </summary>
        public string DR_14ApprovalCode
        {
            get { return this.GetField(14); }
            set
            {
                if (this._TransactionCode == SettlementTransactionCode.CreditReturn)
                {
                    this.SetField(14, SPACE.PadLeft(6, SPACEC));
                    return;
                }

                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "ApprovalCode");
                    return;
                }

                this.SetField(14, value.PadRight(6, SPACEC));
            }
        }

        /// <summary>
        /// This four-character numeric field contains a Local Transaction Date associated with the
        /// transaction being settled (see Table 3.4 for record format). The date supplied must be in
        /// MMDD format and reflect the following industry information. For credits, the date should
        /// be the same date as the capture transaction.
        /// </summary>
        public DateTime DR_15LocalTransactionDate
        {
            get
            {
                string value = this.GetField(15);

                if (string.IsNullOrEmpty(value))
                    return DateTime.MaxValue;

                return new DateTime(9999, Int32.Parse(value.Substring(0, 2)), Int32.Parse(value.Substring(2, 2)));
            }
            set
            {
                this.SetField(15, value.ToString("MMdd"));
            }
        }

        /// <summary>
        /// This six-character numeric field contains a Local Transaction Time associated with the
        /// authorization code being settled (see Table 3.4 for record format). If the transaction was
        /// authorized online, this field must contain the value returned in the original authorization
        /// response message. If the transaction was processed offline, this field must contain a POS
        /// device generated time. This field must appear in HHMMSS format.
        /// </summary>
        public DateTime DR_16LocalTransactionTime
        {
            get
            {
                string value = this.GetField(16);

                if (string.IsNullOrEmpty(value))
                    return DateTime.MaxValue;

                if (value.Length != 6)
                    return DateTime.MaxValue;

                return new DateTime(9999, 1, 1, Int32.Parse(value.Substring(0, 2)), Int32.Parse(value.Substring(2, 2)), Int32.Parse(value.Substring(4, 2)));
            }
            set
            {
                this.SetField(16, value.ToString("hhmmss"));
            }
        }

        /// <summary>
        /// Valid Values: Authorization: value returned in response; Credit - 0
        /// This field contains a one-character Address Verification Result code (see Table 3.4 for record
        /// format). If Address Verification service is being utilized, this field should contain the value
        /// returned in the original authorization response message. If the transaction is a Credit or was
        /// otherwise processed offline, this field should be defaulted to a zero.
        /// </summary>
        public string DR_17AVSResultCode
        {
            get { return this.GetField(17); }
            set
            {
                if (this._TransactionCode == SettlementTransactionCode.CreditReturn)
                {
                    this.SetField(17, "0");
                    return;
                }

                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "AVSResultCode");
                    return;
                }

                if (value.Length != 1)
                {
                    this.AddError(RecordFormat.DR, ErrorType.LENGTH, "AVSResultCode");
                    return;
                }

                this.SetField(17, value);
            }
        }

        /// <summary>
        /// This 15-character field contains a Transaction Identifier associated with the transaction being
        /// settled (see Table 3.4 for record format). If the transaction was authorized online, this field
        /// must contain the value (if returned) from the original authorization response message. If the
        /// Transaction Identifier received in the original authorization response message is less than 15-
        /// character numeric, left-justify and space-fill to 15 bytes in this field. If a value was not
        /// returned in the authorization response or the transaction was processed offline, this field
        /// must be defaulted to zeros.
        /// </summary>
        public string DR_18TransactionIdentifier
        {
            get { return this.GetField(18); }
            set
            {
                if (this._TransactionCode == SettlementTransactionCode.CreditReturn)
                {
                    this.SetField(18, ZERO.PadLeft(15, ZEROC));
                    return;
                }

                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "TransactionIdentifier");
                    return;
                }

                this.SetField(18, value.PadRight(15, ZEROC));
            }
        }

        /// <summary>
        /// This field contains a four-character Transaction Identifier associated with the transaction
        /// being settled (see Table 3.4 for record format). If the transaction was authorized online, this
        /// field must contain the value (if returned) from the original authorization response message. If
        /// a value was not returned in the authorization response or the transaction was processed
        /// offline, this field must be defaulted to spaces.
        /// </summary>        
        public string DR_19ValidationCode
        {
            get { return this.GetField(19); }
            set
            {
                if (this._TransactionCode == SettlementTransactionCode.CreditReturn)
                {
                    this.SetField(19, value.PadRight(4, SPACEC));
                    return;
                }

                ////if (string.IsNullOrEmpty(value))
                ////{
                ////    this.AddError(RecordFormat.DR, ErrorType.REQUIRED, "ValidationCode");
                ////    return;
                ////}

                ////if (value.Length != 4)
                ////{
                ////    this.AddError(RecordFormat.DR, ErrorType.LENGTH, "ValidationCode");
                ////    return;
                ////}

                this.SetField(19, value.PadRight(4, SPACEC));
            }
        }

        /// <summary>
        /// Default - Read Only: SPACE. 
        /// This field contains a one-character Void Indicator (see Table 3.4 for record format). This field
        /// may contain a “V” if the transaction being settled was voided or canceled, although it is
        /// recommended that these transactions be deleted entirely from the settlement batch file and
        /// not be submitted during settlement. For any other transaction status, this field must be
        /// defaulted to a space.
        /// </summary>
        public string DR_20VoidIndicator
        {
            get { return this.GetField(20); }
            set { this.SetField(20, SPACE); }
        }

        /// <summary>
        /// Default - Read Only): 00.
        /// This field contains a two-character numeric code providing additional data on the
        /// characteristics of the transaction being settled (see Table 3.4 for record format). The first
        /// position is utilized to indicate whether a partial authorization reversal is associated with the
        /// transaction being settled. The second position indicates whether a host acknowledgment
        /// (ACK) was received to a POS device generated debit confirmation message. If Authorization
        /// Reversal or Direct Debit transaction are not being supported, this field must be defaulted to
        /// “00.”
        /// </summary>
        public string DR_21TransactionStatusCode
        {
            get { return this.GetField(21); }
            set { this.SetField(21, value); }
        }

        /// <summary>
        /// Default - (Read Only): 0
        /// This field contains the one-character Reimbursement Attribute provided in the original
        /// authorization request message (see Table 3.4 for record format). If the transaction was
        /// processed offline, or the value was not supplied in the original authorization request, this field
        /// should be defaulted to zero.
        /// </summary>
        public string DR_22ReimbursementAttribute
        {
            get { return this.GetField(22); }
            set { this.SetField(22, value); }
        }

        /// <summary>
        /// This 12-character numeric field contains the final settlement amount of the transaction (see
        /// Table 3.4 for record format). The field entry must be right-justified and zero-filled and is
        /// represented in absolute value. This field must always be greater than zero.
        /// </summary>
        public decimal DR_23SettlementAmount
        {
            get
            {
                string value = this.GetField(23);

                if (string.IsNullOrEmpty(value))
                    return 0;

                return Decimal.Parse(value) / 100;
            }
            set
            {
                if (value <= 0.00m)
                {
                    this.AddError(RecordFormat.DR, ErrorType.INVALID, "SettlementAmount");
                    return;
                }

                decimal dAmount = value * 100;
                this.SetField(23, String.Format("{0:f0}", dAmount).PadLeft(12, ZEROC));
            }
        }

        /// <summary>
        /// This 12-character numeric field contains the transaction amount contained in the original
        /// authorization request message (see Table 3.4 for record format). This field is not impacted by
        /// reversals. If multiple authorizations and/or an authorization reversal were supplied, this field
        /// must contain the Authorized Amount from the first authorization response. The amount
        /// entry must be right-justified and zero-filled. If the transaction was voice-center or device
        /// approved, this field must be defaulted to zeros.
        /// </summary>
        public decimal DR_24AuthorizedAmount
        {
            get
            {
                string value = this.GetField(24);

                if (string.IsNullOrEmpty(value))
                    return 0;

                return Decimal.Parse(value) / 100;
            }
            set
            {
                if (value < 0.00m)
                {
                    this.AddError(RecordFormat.DR, ErrorType.INVALID, "AuthorizedAmount");
                    return;
                }

                decimal dAmount = value * 100;
                this.SetField(24, String.Format("{0:f0}", dAmount).PadLeft(12, ZEROC));
            }
        }

        // END BASE GROUP

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public string DR_25OptionalDataGroup
        {
            get
            {
                return this.GetField(25);
            }
            set
            {
                this.SetField(25, value);
            }
        }

        private void InitODGMap()
        {
            for(int i=0; i< 8; i++)
            {
                this._ODGMaps.Add(new OptDataGroupMap());
            }
        }

        public void SetOptionalDataGroup(IOptionalDataGroup odg)
        {
            if(odg == null)
            {
                throw new ArgumentNullException("IOptionalDataGroup argument is null.");
            }

            if (odg.ODGType == Tsys.Sierra1081.Records.ODG.ODG.NotSet)
            {
                throw new RecordException("Optional Data Group type not set.", 10000);
            }

            //set odg
            this._ODGroups[odg.ODGType.GetHashCode() - 1] = odg;

            //update odg mapping: first get the index of the ODGMap by dividing the ODGType hash code - 1 minus 1 by 6 (there's 6 ODGs per ODGMapping)
            int odgMapIndex = (odg.ODGType.GetHashCode() - 1) / 6;

            this._ODGMaps[odgMapIndex].SetODG(odg.ODGType, true);
        }

        public override string BuildRecord(bool isETX)
        {
            //set the ODG mapping for ODGs 25 - 48
            this.SetOptionalDataGroup(new ODG23(this.GetODGMapping(false)));

            //set the ODG mapping for ODGs 1 - 24
            this.SetField(4, "D" + GetODGMapping(true));
            //this.SetField(4, "DP@`D");

            StringBuilder recordStr = new StringBuilder();

            char stx = (char)2;
            char etx = (char)3;
            char etb = (char)23;
            char fs = (char)28;
            char gs = (char)29;
            string retVal = string.Empty;

            for (int i = 0; i < _fields.GetLength(0); i++)  // loop through all of the fields and build the Record value.
                recordStr.Append(_fields[i].ToString());

           
            //build the fields
            //recordStr.Append(base.BuildRecord(isETX));

            //build the ODGs
            for (int i = 0; i < this._ODGroups.Length; i++)
            {
                if(this._ODGroups[i] != null)
                {
                    recordStr.Append(this._ODGroups[i].ToString());
                }
            }

            if (isETX)  // add the default line terminator to the Record.
                recordStr.Append(etx);
            else
                recordStr.Append(etb);

            string result = this.BuildRecord(recordStr.ToString());
            return result;
        }

        private string GetODGMapping(bool isPrimary)
        {
            StringBuilder odgMap = new StringBuilder();

            //we have two different ODG mappings. the first one goes into the Record Type of the Detail Record
            //and the second one goes into odg 23
            if(isPrimary)
            {
                for (int i = 3; i >= 0; i--)
                {
                    odgMap.Append(this._ODGMaps[i].GetRecordType());
                }
            }
            else
            {
                for (int i = 7; i >= 4; i--)
                {
                    odgMap.Append(this._ODGMaps[i].GetRecordType());
                }
            }

            return odgMap.ToString();
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < this._fields.Length; i++)
            {
                switch (i)
                {
                    case 8:  // mask the card number

                        // 4111222233334444XXXX
                        // 01234567890123456789
                        string card = this._fields[i];
                        card = card.Substring(card.Length - 10);
                        card = card.PadLeft(this._fields[i].Length, '*');
                        sb.Append(card);
                        break;

                    default:
                        sb.Append(this._fields[i]);
                        break;
                }

            }

            return sb.ToString();
        }

        private static string GetTransactionCode(SettlementTransactionCode transCode)
        {
            switch(transCode)
            {
                case SettlementTransactionCode.Purchase:
                    return "54";

                case SettlementTransactionCode.CashAdvance:
                    return "55";

                case SettlementTransactionCode.PurchaseCNP:
                    return "56";

                case SettlementTransactionCode.QuasiCash:
                    return "57";

                case SettlementTransactionCode.BillPayment:
                    return "5B";

                case SettlementTransactionCode.AccountFundingPurchase:
                    return "5G";

                case SettlementTransactionCode.AccountFundingPurchaseCNP:
                    return "5H";

                case SettlementTransactionCode.CreditReturn:
                    return "CR";

                default:
                    throw new RecordException(string.Format("Unsupported Settlement Transaction Code: {0}", transCode));
            }
        }
    }
}
