using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records
{
    public class Level3MasterCardLineItem : Level3LineItem
    {
        private const int L3_MC_NUM_OF_FIELDS = 22;
        private const string LINE_ITEM_MC_CARD_TYPE = "MCRD";

        public Level3MasterCardLineItem()
            : base(RECORD_FORMAT, L3_MC_NUM_OF_FIELDS)
        {
            this._fields[5] = LINE_ITEM_MC_CARD_TYPE;

            //set default values for MC L3 properties
            this.ItemUnitOfMeasure = DEFAULT_UNIT_OF_MEASURE.PadRight(12, SPACEC);
            this.TaxTypeApplied = string.Empty.PadLeft(4, SPACEC);
            this.AlternateTaxIdentifier = string.Empty.PadLeft(15, SPACEC);
            this.DiscountAmount = 0m;
            this.ItemDiscountRate = 0m;
            this.DiscountIndicator = "N";
            this.NetGrossIndicator = "N";
            this.DebitCreditIndicator = " ";
            this.ExtendedItemAmount = 0m;
            this.ItemQuantityExpIndicator = " ";
            this.ItemDiscountExpIndicator = " ";
        }

        #region Properties

        /// <summary>
        /// 35 A/N Item Description Left-justified/space filled
        /// </summary>
        public string ItemDescription
        {
            get
            {
                return this._fields[6];
            }
            set
            {
                this._fields[6] = value.PadRight(35, SPACEC);
            }
        }

        /// <summary>
        /// 12 A/N Product Code Left-justified/space filled
        /// </summary>
        public string ProductCode
        {
            get
            {
                return this._fields[7];
            }
            set
            {
                this._fields[7] = value.PadRight(12, SPACEC);
            }
        }

        /// <summary>
        /// 12 NUM Item Quantity Right-justified/zero filled
        /// </summary>        
        public long ItemQuantity
        {
            get
            {
                long val;

                long.TryParse(this._fields[8], out val);

                return val;
            }
            set
            {
                if (value < 0)
                {
                    throw new RecordException("Item Quantity cannot be a negative number", 187004);
                }

                this._fields[8] = value.ToString().PadLeft(12, ZEROC);
            }
        }


        /// <summary>
        /// 12 A/N Item Unit of Measure Left-justified/space filled
        /// </summary>
        public string ItemUnitOfMeasure
        {
            get
            {
                return this._fields[9];
            }
            set
            {
                this._fields[9] = value.PadRight(12, SPACEC);
            }
        }

        /// <summary>
        /// 15 A/N Alternate Tax Identifier Left-justified/space filled
        /// </summary>
        public string AlternateTaxIdentifier
        {
            get
            {
                return this._fields[10];
            }
            set
            {
                this._fields[10] = value.PadRight(15, SPACEC);
            }
        }

        /// <summary>
        /// 4 NUM Tax Rate Applied Right-justified/zero filled
        /// </summary>
        public decimal TaxRateApplied
        {
            get
            {
                decimal val;

                decimal.TryParse(this._fields[11], out val);

                return val / 100;
            }
            set
            {
                if (value < 0.00m)
                {
                    throw new RecordException("Tax Rate cannot be a negative number", 187004);
                }

                else if (value == 0)
                {
                    this.SetField(11, "0.0000");
                }

                decimal dAmount = value * 100;

                this.SetField(11, String.Format("{0:f0}", dAmount).PadLeft(4, ZEROC));
            }
        }

        /// <summary>
        /// 4 A/N Tax Type Applied Left-justified/space filled
        /// </summary>
        public string TaxTypeApplied
        {
            get
            {
                return this._fields[12];
            }
            set
            {
                this._fields[12] = value.PadRight(4, SPACEC);
            }
        }

        /// <summary>
        /// 12 NUM Tax Amount Right-justified/zero filled
        /// </summary>
        public decimal TaxAmount
        {
            get
            {
                decimal val;

                decimal.TryParse(this._fields[13], out val);

                return val / 100;
            }
            set
            {
                if (value < 0.00m)
                {
                    throw new RecordException("Tax Amount cannot be a negative number", 187004);
                }

                decimal dAmount = value * 100;

                this.SetField(13, String.Format("{0:f0}", dAmount).PadLeft(12, ZEROC));
            }
        }

        /// <summary>
        /// 1 A/N Discount Indicator
        /// </summary>
        public string DiscountIndicator
        {
            get
            {
                return this._fields[14];
            }
            set
            {
                this._fields[14] = value.PadLeft(1, SPACEC);
            }
        }

        /// <summary>
        /// 1 A/N Net/Gross Indicator
        /// </summary>
        public string NetGrossIndicator
        {
            get
            {
                return this._fields[15];
            }
            set
            {
                this._fields[15] = value.PadLeft(1, SPACEC);
            }
        }

        /// <summary>
        /// 9 NUM Extended Item Amount Right-justified/zero filled
        /// </summary>
        public decimal ExtendedItemAmount
        {
            get
            {
                decimal val;

                decimal.TryParse(this._fields[16], out val);

                return val / 100;
            }
            set
            {
                if (value < 0.00m)
                {
                    throw new RecordException("Extended Item Amount cannot be a negative number", 187004);
                }

                decimal dAmount = value * 100;

                this.SetField(16, String.Format("{0:f0}", dAmount).PadLeft(9, ZEROC));
            }
        }

        /// <summary>
        /// 1 A/N Debit/Credit Indicator
        /// </summary>
        public string DebitCreditIndicator
        {
            get
            {
                return this._fields[17];
            }
            set
            {
                this._fields[17] = value.PadLeft(1, SPACEC);
            }
        }

        /// <summary>
        /// 12 NUM Discount Amount Left-justified/space filled
        /// </summary>
        public decimal DiscountAmount
        {
            get
            {
                decimal val;

                decimal.TryParse(this._fields[18], out val);

                return val / 100;
            }
            set
            {
                if (value < 0.00m)
                {
                    throw new RecordException("Discount Amount cannot be a negative number", 187004);
                }

                decimal dAmount = value * 100;

                this.SetField(18, String.Format("{0:f0}", dAmount).PadLeft(12, ZEROC));
            }
        }

        /// <summary>
        /// 5 A/N Item Discount Rate Right-justified/zero filled
        /// </summary>
        public decimal ItemDiscountRate
        {
            get
            {
                decimal val;

                decimal.TryParse(this._fields[19], out val);

                return val / 100;
            }
            set
            {
                if (value < 0.00m)
                {
                    throw new RecordException("Item Discount Rate cannot be a negative number", 187004);
                }

                decimal dAmount = value * 100;

                this.SetField(19, String.Format("{0:f0}", dAmount).PadLeft(5, ZEROC));
            }
        }

        /// <summary>
        /// 1 A/N Item Quantity Exponent Indicator Space-fill if unused
        /// </summary>
        public string ItemQuantityExpIndicator
        {
            get
            {
                return this._fields[20];
            }
            set
            {
                this._fields[20] = value.PadLeft(1, SPACEC);
            }
        }

        /// <summary>
        /// 1 A/N Item Discount Exponent Indicator Space-fill if unused
        /// </summary>
        public string ItemDiscountExpIndicator
        {
            get
            {
                return this._fields[21];
            }
            set
            {
                this._fields[21] = value.PadLeft(1, SPACEC);
            }
        }

        #endregion

        public override string BuildRecord(bool isETX)
        {
            Validate();

            return base.BuildRecord(isETX);
        }

        private void Validate()
        {
            if (!this.ItemDescription.IsValid(35, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Item Description: '{0}'", this.ItemDescription), 187004);

            if (!this.ProductCode.IsValid(12, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Product Code: '{0}'", this.ProductCode), 187004);

            if (!this._fields[8].IsValid(12, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid Item Quantity: '{0}'", this.ItemQuantity), 187004);

            if (!this.ItemUnitOfMeasure.IsValid(12, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Item Unit of Measure: '{0}'", this.ItemUnitOfMeasure), 187004);

            if (!this.AlternateTaxIdentifier.IsValid(15, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Alternate Tax Identifier: '{0}'", this.AlternateTaxIdentifier), 187004);

            if (!this._fields[11].IsValid(4, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid Tax Rate Applied: '{0}'", this.TaxRateApplied), 187004);

            if (!this.TaxTypeApplied.IsValid(4, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Tax Type Applied: '{0}'", this.TaxTypeApplied), 187004);

            if (!this._fields[13].IsValid(12, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid Tax Amount: '{0}'", this.TaxAmount), 187004);

            if (!this.DiscountIndicator.IsValid(1, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Discount Indicator: '{0}'", this.DiscountIndicator), 187004);

            if (!this.NetGrossIndicator.IsValid(1, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Net Gross Indicator: '{0}'", this.NetGrossIndicator), 187004);

            if (!this._fields[16].IsValid(9, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid Extended Item Amount: '{0}'", this.ExtendedItemAmount), 187004);

            if (!this.DebitCreditIndicator.IsValid(1, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Debit Credit Indicator: '{0}'", this.DebitCreditIndicator), 187004);

            if (!this._fields[18].IsValid(12, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid Discount Amount: '{0}'", this.DiscountAmount), 187004);

            if (!this._fields[19].IsValid(5, Validator.AlphaNumericOnly))
                throw new RecordException(string.Format("Invalid Item Discount Rate: '{0}'", this.ItemDiscountRate), 187004);

            if (!this.ItemQuantityExpIndicator.IsValid(1, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Item Quantity Exponent Indicator: '{0}'", this.ItemQuantityExpIndicator), 187004);

            if (!this.ItemDiscountExpIndicator.IsValid(1, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Item Discount Exponent Indicator: '{0}'", this.ItemDiscountExpIndicator), 187004);
        }
    }
}
