using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.TsysUtility;

namespace Tsys.Sierra1081.Records
{
    public class Level3VisaLineItem : Level3LineItem
    {
        private const int L3_VISA_NUM_OF_FIELDS = 16;
        private const string LINE_ITEM_VISA_CARD_TYPE = "VISA";
        


        public Level3VisaLineItem()
            : base(RECORD_FORMAT, L3_VISA_NUM_OF_FIELDS)
        {
            this._fields[5] = LINE_ITEM_VISA_CARD_TYPE;

            //set default values for Visa L3 properties
            this.ItemCommodityCode = DEFAULT_COMMODITY_CODE;
            this.UnitOfMeasure = DEFAULT_UNIT_OF_MEASURE;
            this.DiscountPerLineItem = 0m;

        }

        #region Properties

        /// <summary>
        /// 12 A/N Item Commodity Code Left-justified/space filled
        /// </summary>
        public string ItemCommodityCode
        {
            get
            {
                return this._fields[6];
            }
            set
            {
                this._fields[6] = value.PadRight(12, SPACEC);
            }
        }

        /// <summary>
        /// 35 A/N Item Description Left-justified/space filled
        /// </summary>
        public string ItemDescription
        {
            get
            {
                return this._fields[7];
            }
            set
            {
                this._fields[7] = value.PadRight(35, SPACEC);
            }
        }

        /// <summary>
        /// 12 A/N Product Code Left-justified/space filled
        /// </summary>
        public string ProductCode
        {
            get
            {
                return this._fields[8];
            }
            set
            {
                this._fields[8] = value.PadRight(12, SPACEC);
            }
        }

        /// <summary>
        /// 12 NUM Quantity Right-justified/zero filled Four decimal places implied
        /// </summary>
        public decimal Quantity
        {
            get
            {
                decimal val;

                decimal.TryParse(this._fields[9], out val);

                return val / 10000;
            }
            set
            {
                if (value < 0)
                {
                    throw new RecordException("Quantity cannot be a negative number", 187003);
                }

                //this._fields[9] = value.ToString().PadLeft(12, ZEROC);

                decimal dQuantity = value * 10000;
                this.SetField(9, String.Format("{0:f0}", dQuantity).PadLeft(12, ZEROC));
            }
        }

        /// <summary>
        /// 12 A/N Unit of Measure/Code Left-justified/space filled
        /// </summary>
        public string UnitOfMeasure
        {
            get
            {
                return this._fields[10];
            }
            set
            {
                this._fields[10] = value.PadRight(12, SPACEC);
            }
        }

        /// <summary>
        /// 12 NUM Unit Cost Right-justified/zero filled Four decimal places implied
        /// </summary>
        public decimal UnitCost
        {
            get
            {
                decimal val;

                decimal.TryParse(this._fields[11], out val);

                return val / 10000;
            }
            set
            {
                if (value < 0.00m)
                {
                    throw new RecordException("Unit Cost cannot be a negative number", 187003);
                }

                decimal dAmount = value * 10000;

                this.SetField(11, String.Format("{0:f0}", dAmount).PadLeft(12, ZEROC));
            }
        }

        /// <summary>
        /// 12 NUM VAT/Tax Amount Right-justified/zero filled
        /// </summary>
        public decimal VATTaxAmt
        {
            get
            {
                decimal val;

                decimal.TryParse(this._fields[12], out val);

                return val / 100;
            }
            set
            {
                if (value < 0.00m)
                {
                    throw new RecordException("VAT/Tax Amount cannot be a negative number", 187003);
                }

                decimal dAmount = value * 100;

                this.SetField(12, String.Format("{0:f0}", dAmount).PadLeft(12, ZEROC));
            }
        }

        /// <summary>
        /// 4 NUM VAT/Tax Rate Right-justified/zero filled
        /// </summary>
        public decimal VATTaxRate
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
                    throw new RecordException("VAT/Tax Rate cannot be a negative number", 187003);
                }

                decimal dAmount = value * 100;

                this.SetField(13, String.Format("{0:f0}", dAmount).PadLeft(4, ZEROC));
            }
        }

        /// <summary>
        /// 12 NUM Discount Per Line Item Right-justified/zero filled
        /// </summary>
        public decimal DiscountPerLineItem
        {
            get
            {
                decimal val;

                decimal.TryParse(this._fields[14], out val);

                return val / 100;
            }
            set
            {
                if (value < 0.00m)
                {
                    throw new RecordException("Discount Per Line Item Amount cannot be a negative number", 187003);
                }

                decimal dAmount = value * 100;

                this.SetField(14, String.Format("{0:f0}", dAmount).PadLeft(12, ZEROC));
            }
        }

        /// <summary>
        /// 12 NUM Line Item Total Right-justified/zero filled
        /// </summary>
        public decimal LineItemTotal
        {
            get
            {
                decimal val;

                decimal.TryParse(this._fields[15], out val);

                return val / 100;
            }
            set
            {
                if (value < 0.00m)
                {
                    throw new RecordException("Line Item Total Amount cannot be a negative number", 187003);
                }

                decimal dAmount = value * 100;

                this.SetField(15, String.Format("{0:f0}", dAmount).PadLeft(12, ZEROC));
            }
        }

        #endregion

        public override string BuildRecord(bool isETX)
        {
            //first we validate
            Validate();

            //then we build and return
            return base.BuildRecord(isETX);
        }

        private void Validate()
        {
            if (!this.ItemCommodityCode.IsValid(12, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Item Commodity Code: '{0}'", this.ItemCommodityCode), 187003);

            if (!this.ItemDescription.IsValid(35, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Item Description: '{0}'", this.ItemDescription), 187003);

            if (!this.ProductCode.IsValid(12, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Product Code: '{0}'", this.ProductCode), 187003);

            if (!this._fields[9].IsValid(12, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid Quantity: '{0}'", this._fields[9]), 187003);

            if (!this.UnitOfMeasure.IsValid(12, Validator.AlphaNumericWithSpaceOnly))
                throw new RecordException(string.Format("Invalid Unit of Measure: '{0}'", this.UnitOfMeasure), 187003);

            if (!this._fields[11].IsValid(12, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid Unit Cost: '{0}'", this._fields[11]), 187003);

            if (!this._fields[12].IsValid(12, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid VAT/Tax Amount: '{0}'", this._fields[12]), 187003);

            if (!this._fields[13].IsValid(4, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid VAT/Tax Rate: '{0}'", this._fields[13]), 187003);

            if (!this._fields[14].IsValid(12, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid Discount Per Line Item: '{0}'", this._fields[14]), 187003);

            if (!this._fields[15].IsValid(12, Validator.NumericOnly))
                throw new RecordException(string.Format("Invalid Line Item Total: '{0}'", this._fields[15]), 187003);
        }
    }
}
