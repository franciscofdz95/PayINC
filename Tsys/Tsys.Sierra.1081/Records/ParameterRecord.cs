using System;
using System.Collections.Generic;
using System.Text;
using Tsys.Sierra1081.Batch;
using Tsys.Sierra1081.Merchants;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records
{
    public class ParameterRecord : BaseRecord
    {
        private bool _IsDirectMarketing = false;

        public ParameterRecord(TransactionCode trtype, bool isL3)
            : base(TsysValidator.RF_PARAMETER_RECORD, 13)
        {
            if (isL3)
            {
                this.SetField(1,"5");
            }
            else
            {
                this.SetField(1, "1");      // Single Batch
            }

            this.SetField(2, ".");  
            this.SetField(3, "Z");
            this.SetField(4, "P@@@@");
            this.SetField(5, "840");
            this.SetField(11, "00001");

            if(trtype == TransactionCode.PurchaseCNP
                || trtype == TransactionCode.AccountFundingPurchaseCNP)
            {
                this._IsDirectMarketing = true;
            }

        }


        public ParameterRecord(ITASBatch batch)
            : base(TsysValidator.RF_PARAMETER_RECORD, 13)
        {

            if (batch.Merchant.Classification == MerchantClassification.MOTO
                || batch.Merchant.Classification == MerchantClassification.ECOMMERCE)
            {
                this._IsDirectMarketing = true;
            }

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
            this.SetField(4, "P@@@@");
            this.SetField(5, "840");
            this.SetField(11, "00001");

            this.PR_06CityCode = batch.Merchant.BusinessZip;
            this.PR_07MerchantCategoryCode = batch.Merchant.SicCode;
            this.PR_08MerchantName = batch.Merchant.BusinessDBAName;

            //for ecomm and moto put phone number
            this.PR_09MerchantCity = batch.Merchant.BusinessCity;
            this.PR_10MerchantState = batch.Merchant.BusinessState;
            this.PR_11MerchantLocationNumber = batch.Merchant.MerchantLocationNumber;
            this.PR_12TerminalIDNumber = batch.Merchant.TID;

        }


        /// <summary>
        /// Default: (read only): K
        /// </summary>
        public string PR_00RecordFormat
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
        public string PR_01ApplicationType
        {
            get { return this.GetField(1); }
            set { this.SetField(1, value); }
        }

        /// <summary>
        /// Default: (read only): .
        /// </summary>
        public string PR_02MessageDelimiter
        {
            get { return this.GetField(2); }
        }

        /// <summary>
        /// Default: (read only): Z
        /// </summary>
        public string PR_03X25RoutingID
        {
            get { return this.GetField(3); }
        }

        /// <summary>
        /// Default - Read Only: P@@@@
        /// </summary>
        public string PR_04RecordType
        {
            get { return this.GetField(4); }
        }

        /// <summary>
        /// Default: 840 (USA)
        /// This field contains a three-character numeric number assigned by the merchant’s bank to
        /// identify the merchant’s country location (see Table 3.3, Table 3.5 for record formats). U.S.
        /// merchants should utilize “840.” This field should be configurable as a parameter.
        /// </summary>
        public string PR_05CountryCode
        {
            get { return this.GetField(5); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.PR, ErrorType.REQUIRED, "CountryCode");
                    return;
                }

                if (value.Length != 3)
                {
                    this.AddError(RecordFormat.PR, ErrorType.LENGTH, "CountryCode");
                    return;
                }

                this.SetField(5, value);
            }
        }

        /// <summary>
        /// This field contains a nine-character value assigned by the merchant’s bank or processor to
        /// identify the merchant Postal/ZIP Code (see Table 3.3 for record format). This field entry
        /// must be identical to the value provided in the original authorization request. The field entry
        /// must be left-justified and space-filled to nine positions. This field should be configurable as a
        /// parameter.
        /// </summary>
        public string PR_06CityCode
        {
            get { return this.GetField(6); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.PR, ErrorType.REQUIRED, "CityCode");
                    return;
                }

                if (value.Length > 9)
                {
                    this.AddError(RecordFormat.PR, ErrorType.LENGTH, "CityCode");
                    return;
                }

                this.SetField(6, value.PadRight(9, SPACEC));
            }
        }

        /// <summary>
        /// This field contains a four-character numeric number assigned by the merchant’s bank or
        /// processor to identify a merchant’s industry classification (see Table 3.3 for record format).
        /// This field entry must contain the same value submitted in the original authorization request.
        /// This field should be configurable as a parameter.
        /// </summary>
        public string PR_07MerchantCategoryCode
        {
            get { return this.GetField(7); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.PR, ErrorType.REQUIRED, "MerchantCategoryCode");
                    return;
                }

                if (value.Length != 4)
                {
                    this.AddError(RecordFormat.PR, ErrorType.LENGTH, "MerchantCategoryCode");
                    return;
                }

                this.SetField(7, value);
            }
        }

        /// <summary>
        /// This 25-character field contains the merchant name as provided to the bank or processor. The
        /// Merchant Name provided will appear on the cardholder’s statement. This field entry must be
        /// left-justified and space-filled. This field should be configurable as a parameter.
        /// </summary>
        public string PR_08MerchantName
        {
            get { return this.GetField(8); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.PR, ErrorType.REQUIRED, "MerchantName");
                    return;
                }

                string merchantName = value;

                if (merchantName.Length > 25)
                    merchantName = merchantName.Substring(0, 25);

                if (merchantName.Length < 25)
                    merchantName = merchantName.PadRight(25, SPACEC);

                this.SetField(8, merchantName);
            }
        }

        /// <summary>
        /// This 13-character field contains the merchant city as provided to the bank or processor. The
        /// Merchant Location provided will appear on the cardholder’s statement. This field entry must
        /// be left-justified and space-filled. If the merchant is categorized as a Direct Marketer, this field
        /// should contain a Cardholder Service Phone Number (Section 4.60). This field should be
        /// configurable as a parameter. This field can be used for e-mail or URL.
        /// </summary>        
        public string PR_09MerchantCity
        {
            get { return this.GetField(9); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.PR, ErrorType.REQUIRED, "MerchantCity");
                    return;
                }

                string merchantCity = value;

                if (!this._IsDirectMarketing)
                {
                    if (merchantCity.Length > 13)
                        merchantCity = merchantCity.Substring(0, 13);

                    if (merchantCity.Length < 13)
                        merchantCity = merchantCity.PadRight(13, SPACEC);
                }
                else
                {
                    string csPhoneNumber = merchantCity.Replace("-", "").Replace(" ", ""); //  "888-8517558  ";
                    csPhoneNumber = csPhoneNumber.Insert(3, "-");
                    csPhoneNumber = csPhoneNumber.Length > 13 ? csPhoneNumber.Substring(0, 13) : csPhoneNumber.PadRight(13, SPACEC);

                    merchantCity = csPhoneNumber;
                }

                this.SetField(9, merchantCity);
            }
        }

        /// <summary>
        /// This two-character field contains the merchant state as provided to the bank or processor.
        /// The Merchant State/Province provided will appear on the cardholder’s statement. This field
        /// entry must be left-justified and space-filled. This field may contain only uppercase letters.
        /// This field should be configurable as a parameter.
        /// </summary>
        public string PR_10MerchantState
        {
            get { return this.GetField(10); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.PR, ErrorType.REQUIRED, "MerchantState");
                    return;
                }

                if (value.Length != 2)
                {
                    this.AddError(RecordFormat.PR, ErrorType.LENGTH, "MerchantState");
                    return;
                }

                this.SetField(10, value.ToUpper());
            }
        }

        /// <summary>
        /// Default: 00001.
        /// This field contains a five-character value providing additional information on the location of
        /// the merchant (see Table 3.3 for record format). Unless otherwise specified by the merchant’s
        /// bank or processor, this field should be defaulted to 00001.
        /// </summary>
        public string PR_11MerchantLocationNumber
        {
            get { return this.GetField(11); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    //this.AddError(RecordFormat.PR, ErrorType.REQUIRED, "MerchantLocationNumber");
                    //return;
                    this.SetField(11, "00001");
                }
                else
                {
                    if (value.Length != 5)
                    {
                        this.AddError(RecordFormat.PR, ErrorType.LENGTH, "MerchantLocationNumber");
                        return;
                    }

                    this.SetField(11, value);
                }
            }
        }

        /// <summary>
        /// This eight-character numeric field contains the number to accommodate a POS device
        /// tracking number (see Table 3.16 for record format). This field is also known as the “V”
        /// number.
        /// NOTE: The “V” alpha character must be changed to numeric seven when sending
        /// this field. When this property is set the "V" is converted to a 7 automatically.
        /// </summary>
        public string PR_12TerminalIDNumber
        {
            get { return this.GetField(12); }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    this.AddError(RecordFormat.PR, ErrorType.REQUIRED, "TerminalIDNumber");
                    return;
                }

                if (value.Length != 8)
                {
                    this.AddError(RecordFormat.PR, ErrorType.LENGTH, "TerminalIDNumber");
                    return;
                }

                //if (value.Substring(0, 1) != "V")
                //{
                //    this.AddError(RecordFormat.PR, ErrorType.INVALID, "TerminalIDNumber");
                //    return;
                //}

                if (value.Substring(0, 1) == "V")
                {
                    this.SetField(12, "7" + value.Substring(1, 7));
                }
                else
                {
                    this.SetField(12, value);
                }

            }
        }
        
    }
}
