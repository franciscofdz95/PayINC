using System;
using System.Collections.Generic;
using System.Text;
using Tsys.Sierra1081.Batch;
using Tsys.TsysUtility;
using System.IO;
using Tsys.Sierra1081.Logging;

namespace Tsys.Sierra1081.Records
{
    public class HeaderRecord : BaseRecord
    {
        private static ILogging _TASBatchLog = new TASLogging();
        public HeaderRecord(bool isL3)
            : base(TsysValidator.RF_HEADER_RECORD, 20)
        {
            if (isL3)
            {
                this.SetField(1, "5");
            }
            else
            {
                this.SetField(1, "1");      // Single Batch
            }

            this.SetField(2, ".");
            this.SetField(3, "Z");
            this.SetField(4, "H@@@R");
            this.SetField(11, "Q");
            this.SetField(12, "D");
            this.SetField(13, "840");
            this.SetField(14, "00");
            this.SetField(15, "708");
            this.SetField(16, DateTime.Now.ToString("MMdd"));
            this.SetField(18, "0");

            //odg 2
            string odg2 = RecordConstants.DEFAULT_CARDHOLDER_MERCHANT_PHONE;
            //odg 5
            string odg5 = RecordConstants.DEVELOPER_ID;

            this.SetField(19, odg2 + odg5);
        }


        public HeaderRecord(ITASBatch batch)
            : base(TsysValidator.RF_HEADER_RECORD, 20)
        {
            if (batch.IsLevel3)
            {
                this.SetField(1, "5");
            }
            else
            {
                this.SetField(1, "1");      // Single Batch
            }
            this.SetField(2, ".");
            this.SetField(3, "Z");
            this.SetField(4, "H@@@R");
            this.SetField(11, "Q");
            this.SetField(12, "D");
            this.SetField(13, "840");
            this.SetField(14, "00");
            this.SetField(15, "708");
            this.SetField(16, DateTime.Now.ToString("MMdd"));
            this.SetField(18, "0");

            //set merchant dependent attributes
            this.HR_05AcquirerBIN = batch.Merchant.AcquirerBin;
            this.HR_06AgentBankNumber = batch.Merchant.AgentBank;
            this.HR_07AgentChainNumber = batch.Merchant.AgentChain;

            this.HR_08MerchantNumber = batch.Merchant.MerchantNumber;
            this.HR_09StoreNumber = batch.Merchant.StoreNumber;
            this.HR_10TerminalNumber = batch.Merchant.TerminalNumber;

            string batchId = batch.BatchNumber.ToString();

            //set batch id
            this.SetField(17, batchId.ToString().PadLeft(3, ZEROC));

            //odg 2
            string odg2;
            if (string.IsNullOrEmpty(batch.Merchant.BusinessDBAPhone) && string.IsNullOrEmpty(batch.Merchant.CustomerServicePhone))
            {

                odg2 = RecordConstants.DEFAULT_CARDHOLDER_MERCHANT_PHONE;
            }
            else
            {
                if (!string.IsNullOrEmpty(batch.Merchant.BusinessDBAPhone) && string.IsNullOrEmpty(batch.Merchant.CustomerServicePhone))
                {
                    odg2 = (batch.Merchant.BusinessDBAPhone + "949-7881010");
                }
                else if (!string.IsNullOrEmpty(batch.Merchant.CustomerServicePhone) && string.IsNullOrEmpty(batch.Merchant.BusinessDBAPhone))
                {
                    odg2 = (batch.Merchant.CustomerServicePhone + "949-7881010");
                }
                else
                {
                    odg2 = (batch.Merchant.BusinessDBAPhone + batch.Merchant.CustomerServicePhone);
                }
            }
            //RecordConstants.DEFAULT_CARDHOLDER_MERCHANT_PHONE;
            //odg 5
            string odg5 = RecordConstants.DEVELOPER_ID;
            _TASBatchLog.Info("print odg2 - " + odg2);
            this.SetField(19, odg2 + odg5);
        }

        /// <summary>
        /// Default - Read Only: K
        /// </summary>
        public string HR_00RecordFormat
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
        public string HR_01ApplicationType
        {
            get { return this.GetField(1); }
            set { this.SetField(1, value); }
        }

        /// <summary>
        /// Default - Read Only: .
        /// </summary>
        public string HR_02MessageDelimiter
        {
            get { return this.GetField(2); }
        }

        /// <summary>
        /// Default - Read Only: Z
        /// </summary>
        public string HR_03X25RoutingID
        {
            get { return this.GetField(3); }
        }

        /// <summary>
        /// Default - Read Only: H@@@@
        /// </summary>
        public string HR_04RecordType
        {
            get { return this.GetField(4); }
        }

        /// <summary>
        /// This field contains a six-character numeric Bank Identification Number (BIN) issued by the
        /// merchant’s member bank or processor (see Table 3.1 for record format). The Acquirer BIN
        /// identifies the member bank or processor that signed the merchant using the POS application.
        /// This field should be configurable as a parameter.        
        /// </summary>
        public string HR_05AcquirerBIN
        {
            get { return this.GetField(5); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "AcquirerBIN");
                    return;
                }

                if (value.Length != 6)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "AcquirerBIN");
                    return;
                }

                this.SetField(5, value);
            }
        }

        /// <summary>
        /// This field contains a six-character numeric number assigned by the merchant’s bank or
        /// processor (see Table 3.1 for record format). This field is issued by the merchant’s member
        /// bank or processor for purposes of identifying a specific agent entity of the member bank or
        /// processor. This number must be right-justified and zero-filled. This field should be
        /// configurable as a parameter.
        /// </summary>
        public string HR_06AgentBankNumber
        {
            get { return this.GetField(6); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "AgentBankNumber");
                    return;
                }

                if (value.Length != 6)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "AgentBankNumber");
                    return;
                }

                this.SetField(6, value);
            }
        }

        /// <summary>
        /// This field contains a six-character numeric number assigned by the merchant’s bank or
        /// processor (see Table 3.1 for record format). This field is issued by the merchant’s member
        /// bank or processor for purposes of identifying a specific chain of an agent organization. This
        /// number must be right-justified and zero-filled. This field should be configurable as a
        /// parameter.
        /// </summary>
        public string HR_07AgentChainNumber
        {
            get { return this.GetField(7); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "AgentChainNumber");
                    return;
                }

                if (value.Length != 6)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "AgentChainNumber");
                    return;
                }

                this.SetField(7, value);
            }
        }

        /// <summary>
        /// This field contains a 12-character numeric number assigned by the merchant’s bank or
        /// processor (see Table 3.1 for record format). This field contains a unique non-zero number
        /// used to identify the merchant within the member systems. This field should be configurable
        /// as a parameter.
        /// </summary>
        public string HR_08MerchantNumber
        {
            get { return this.GetField(8); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "MerchantNumber");
                    return;
                }

                if (value.Length != 12)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "MerchantNumber");
                    return;
                }

                this.SetField(8, value);
            }
        }

        /// <summary>
        /// This four-character numeric field contains a number assigned by the merchant’s bank or
        /// processor (see Table 3.1 for record format). This field is used to identify a specific merchant
        /// vstore location within the member systems. This number must be right-justified and zerofilled.
        /// This field should be configurable as a parameter.
        /// </summary>        
        public string HR_09StoreNumber
        {
            get { return this.GetField(9); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "StoreNumber");
                    return;
                }

                if (value.Length != 4)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "StoreNumber");
                    return;
                }

                this.SetField(9, value);
            }
        }

        /// <summary>
        /// This four-character numeric field contains a number assigned by the merchant’s bank or
        /// processor (see Table 3.1 for record format). This field contains a number used to identify a
        /// specific store terminal within the member systems. This number must be right-justified and
        /// zero-filled. This field must be configurable as a parameter.
        /// </summary>
        public string HR_10TerminalNumber
        {
            get { return this.GetField(10); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "TerminalNumber");
                    return;
                }

                if (value.Length != 4)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "TerminalNumber");
                    return;
                }

                this.SetField(10, value);
            }
        }

        /// <summary>
        /// Default - (Read Only): Q (Third Party Software Developer).
        /// This field contains a one-character value used to identify the device and type of the merchant
        /// submitting the settlement batch (see Table 3.1 for record format). Table 4.21 provides a
        /// summary of currently defined values. This field should be configurable as a parameter.
        /// </summary>
        public string HR_11DeviceCode
        {
            get { return this.GetField(11); }
        }

        /// <summary>
        /// Default: D (Direct Marketing).
        /// This field contains a one-character value used to identify the industry type of the merchant
        /// submitting the settlement batch (see Table 3.1 for record format). Table 4.32 provides a
        /// summary of currently defined values. This field should be configurable as a parameter.
        /// </summary>
        public string HR_12IndustryCode
        {
            get { return this.GetField(12); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "IndustryCode");
                    return;
                }

                if (value.Length != 1)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "IndustryCode");
                    return;
                }

                this.SetField(12, value);
            }
        }

        /// <summary>
        /// Default: 840 (USD)
        /// This field contains a three-character numeric number assigned by the merchant’s bank to
        /// identify the merchant’s settlement currency (see Table 3.1 for record format). “840” denotes
        /// U.S. dollars. This field should be configurable as a parameter.
        /// </summary>
        public string HR_13CurrencyCode
        {
            get { return this.GetField(13); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "CurrencyCode");
                    return;
                }

                if (value.Length != 3)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "CurrencyCode");
                    return;
                }

                this.SetField(13, value);
            }
        }

        /// <summary>
        /// Default: 00 (English).
        /// This field contains a two-character numeric language indicator. Table 4.33 provides a
        /// summary of currently defined values (see Table 3.1 for record format). This field should be
        /// configurable as a parameter.
        /// </summary>
        public string HR_14LanguageIndicator
        {
            get { return this.GetField(14); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "LanguageIndicator");
                    return;
                }

                if (value.Length != 2)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "LanguageIndicator");
                    return;
                }

                this.SetField(14, value);
            }
        }

        /// <summary>
        /// Default: 705
        /// This field contains a three-character numeric code used to calculate the local time within the
        /// TSYS Acquiring Solutions authorization system (see Table 3.1 for record format). The
        /// differential is assigned by the merchant’s bank or processor and provides the standard local
        /// time zone differential from Greenwich Mean Time (GMT). The first digit specifies the
        /// direction of the differential and offset increment as well as whether daylight savings is
        /// observed. The last two-character numeric specifies the magnitude of the differential. This
        /// field should be configurable as a parameter.
        /// </summary>
        public string HR_15TimeZoneDifferential
        {
            get { return this.GetField(15); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "TimeZoneDifferential");
                    return;
                }

                if (value.Length != 3)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "TimeZoneDifferential");
                    return;
                }

                this.SetField(15, value);
            }
        }

        /// <summary>
        /// Default: current month and day (MMDD)
        /// This four-character numeric field contains the transmission date of the settlement batch. The
        /// transmission date must be provided in MMDD format.
        /// </summary>
        public DateTime HR_16BatchTransmissionDate
        {
            get
            {
                string value = this.GetField(16);

                if (string.IsNullOrEmpty(value))
                    return DateTime.MaxValue;

                return new DateTime(9999, Int32.Parse(value.Substring(0, 2)), Int32.Parse(value.Substring(2, 2)));
            }
            set
            {
                this.SetField(16, value.ToString("MMdd"));
            }
        }

        /// <summary>
        /// This field contains a three-character numeric batch sequence number generated by the POS
        /// device. The batch number must be a number within the range of 001-999. If the POS device
        /// is automatically incrementing the batch number, it should automatically advance the number
        /// from 999 to 001 (000 is invalid). Batch Numbers must not be reused or repeated within five
        /// consecutive days. This field should be configurable as a parameter.
        /// </summary>
        public int HR_17BatchNumber
        {
            get
            {
                string value = this.GetField(17);

                if (string.IsNullOrEmpty(value))
                    return 0;

                return Int32.Parse(value);
            }
            set
            {
                if (value >= 1000 || value <= 0)
                {
                    this.AddError(RecordFormat.HR, ErrorType.LENGTH, "BatchNumber");
                    return;
                }

                this.SetField(17, value.ToString().PadLeft(3, ZEROC));
            }
        }

        /// <summary>
        /// Default: 0 (Not Blocked).
        /// Valid Values: 0 | 2
        /// The blocking indicator field is used to specify whether settlement records are being
        /// concatenated into a single settlement block (see Table 3.1 for record format). Transaction
        /// blocking is beneficial in that it optimizes message size which serves to expedite the overall
        /// settlement process by minimizing the total number of settlement packets to be transmitted
        /// over the network. The maximum block size, including framing characters STX, ETB/ETX
        /// and LRC, must not exceed 640 bytes. To ensure that this threshold is not exceeded, it is
        /// recommended that no more than three records be concatenated within a single settlement
        /// block. Records may not be divided or segmented across blocks.
        /// The data capture Header record may not be blocked with the other records in the batch. This
        /// restriction does not apply to Parameter, Detail, or Trailer records which may be blocked
        /// together.
        /// This one-character numeric field must contain either a “0” (No Blocking) or a “2” (Blocking).
        /// When transactions are blocked, the first three fields (record format, application type, and
        /// message delimiter) are not present in the second and third records contained in the block.
        /// Figure 4.1 represents an example of a blocked record.
        /// </summary>
        public string HR_18BlockingIndicator
        {
            get { return this.GetField(18); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.HR, ErrorType.REQUIRED, "BlockingIndicator");
                    return;
                }

                switch (value)
                {
                    case "0":
                    case "2":
                        this.SetField(18, value);
                        break;
                    default:
                        this.AddError(RecordFormat.HR, ErrorType.INVALID, "BlockingIndicator");
                        break;
                }
            }
        }

        public string getRecordType()
        {
            return RecordConstants.RECORD_TYPE_HEADER;
        }

    }
}
