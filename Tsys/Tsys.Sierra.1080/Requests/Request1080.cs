using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Merchant;
using Tsys.Sierra1080.Fields;
using Tsys.Sierra1080.Groups.GroupI;
using Tsys.Sierra1080.Groups.GroupIII;
using Tsys.Sierra1080.Transaction;
using Tsys.Sierra1080.Groups;

namespace Tsys.Sierra1080.Requests
{
    public abstract class Request1080
    {
        protected G1 _AuthorizationGroup;

        protected G3[] _GroupIIIFields = new G3[201];

        protected ITASMerchant _Merchant;

        protected ITASTransaction _Transaction;

        public Request1080()
        {

        }

        public Request1080(ITASMerchant merchant, ITASTransaction trans)
        {
            this._Merchant = merchant;
            this._Transaction = trans;

            this.InitG1Fields();
            if (trans.CardType.Equals( CardType.CT_307_AMEX_03_15))
                this.InitG3Fields(trans.CardType);
            else
                this.InitG3Fields();
        }

        public G1 AuthorizationGroup
        {
            get
            {
                return this._AuthorizationGroup;
            }
        }

        public IEnumerable<G3> GroupIIIFields
        {
            get
            {
                return this._GroupIIIFields.Cast<G3>();
            }
        }

        protected virtual void InitG1Fields()
        {
            //set G1 fields
            this._AuthorizationGroup = new G1()
            {
                //merchant specific fields
                AcquirerBIN = this._Merchant.AcquirerBin,
                MerchantNumber = this._Merchant.MerchantNumber,
                StoreNumber = this._Merchant.StoreNumber,
                TerminalNumber = this._Merchant.TerminalNumber,
                MerchantName = this._Merchant.MerchantName,
                MerchantCity = this._Merchant.MerchantCity,
                MerchantStateCode = this._Merchant.MerchantStateCode,
                MCC = this._Merchant.MCC,
                CityCode = this._Merchant.PostalCode,

                //transaction specific fields
                TransactionCode = this._Transaction.TransCode,
                TransAmount = this._Transaction.Amount,
                ReturnAmount = this._Transaction.ReturnAmount,

                //avs
                BillingAddress = this._Transaction.BillingAddress,
                BillingPostalCode = this._Transaction.BillingPostalCode,


                //card info
                CardExpMMYY = this._Transaction.CardExpMMYY,
                CardNumber = this._Transaction.CardNumber,
                Track1Data = this._Transaction.Track1Data,
                Track2Data = this._Transaction.Track2Data,
                CVV = this._Transaction.CVV,

                IsInstallment = this._Transaction.IsInstallment,
                IsRecurring = this._Transaction.IsRecurring,



            };

            //set trans seq number
            string transSeq = this._Transaction.TransID.ToString();

            if(transSeq.Length > 4)
            {
                transSeq = transSeq.Substring(transSeq.Length - 4);
            }

            this._AuthorizationGroup.TransSeqNumber = transSeq.PadLeft(4, '0');

            if(this._Transaction.TransCode == TransactionCode.OnlineAuthReversal)
            {
                //set auth reversal fields
                this._AuthorizationGroup.AuthCode = this._Transaction.AuthCode;
                this._AuthorizationGroup.TransactionIdentifier = this._Transaction.TransactionIdentifier;
                this._AuthorizationGroup.RetrievalRefNumber = this._Transaction.RetrievalReferenceNumber;
                this._AuthorizationGroup.TransDate = this._Transaction.OriginalTransDate.ToString("MMddyy");
                this._AuthorizationGroup.TransTime = this._Transaction.OriginalTransDate.ToString("HHmmss");

            }

            if (this._Transaction.IsRecurring || this._Transaction.IsInstallment)
                this._AuthorizationGroup.RequestedACI = RequestedACI.Recurring;
            else if (this._Transaction.TransCode == TransactionCode.OnlineAuthReversal)
                //Sravan TODO
                //this._AuthorizationGroup.RequestedACI = (RequestedACI)Enum.Parse(typeof(RequestedACI), _Transaction.ReturnedACI.ToString());
                this._AuthorizationGroup.RequestedACI = RequestedACI.Not_CPS_Capable;
            else
                this._AuthorizationGroup.RequestedACI = RequestedACI.CPS_Capable;

            this.SetCardholderIdCode();
            this.SetAccountDataSource();
            this.SetIndustryCode();
        }

        protected virtual void InitG3Fields()
        {
            SetCommonG3Fields();

            //g3v027 - POS Data: This group is present on all transactions.
            this.SetGroup3Field(GetG3V027());
        }

        protected virtual void InitG3Fields(CardType cardType)
        {

            SetCommonG3Fields();

            //g3v027 - POS Data: This group is present on all transactions.
            this.SetGroup3Field(GetG3V027(cardType));
        }

        private void SetCommonG3Fields()
        {
            //always send G3v20
            this.SetGroup3Field(new G3v020());
            this.SetGroup3Field(new G3v022());
            this.SetGroup3Field(new G3v026());

            //set based on transaction code
            if (this._Transaction.TransCode == TransactionCode.CardNotPresent
                || this._Transaction.TransCode == TransactionCode.Purchase)
            {

                //if we're doing a CNP trans, then add cvv
                if (this._Transaction.TransCode == TransactionCode.CardNotPresent && !this._Transaction.IsRecurring)
                {
                    this.SetGroup3Field(new G3v007(this._Transaction.CVV));
                }

                //if merchant is moto or ecomm then add the indicator
                if (this._Merchant.MerchantType == MerchantType.MOTO)
                {
                    if(this._Transaction.IsRecurring)
                        this.SetGroup3Field(new G3v014(MotoEcommIndicator.RecurringMoto));
                    else
                        this.SetGroup3Field(new G3v014(MotoEcommIndicator.OneTimeMoto));
                }
                else if (this._Merchant.MerchantType == MerchantType.Ecommerce)
                {
                    if (this._Transaction.IsRecurring)
                        this.SetGroup3Field(new G3v014(MotoEcommIndicator.RecurringMoto));
                    else
                        this.SetGroup3Field(new G3v014(MotoEcommIndicator.NonAuthenticatedSecureChannel));
                }
            }

        }

        protected virtual void SetAccountDataSource()
        {
            if(!string.IsNullOrEmpty(this._Transaction.Track2Data))
            {
                //set track 2 read
                this._AuthorizationGroup.AccountDataSourceCode = AccountDataSourceCode.TrackTwoRead;
            }
            else if(!string.IsNullOrEmpty(this._Transaction.Track1Data))
            {
                //set track 1 read
                this._AuthorizationGroup.AccountDataSourceCode = AccountDataSourceCode.TrackOneRead;
            }
            else
            {
                //set based on merchant classification
                switch(this._Merchant.MerchantType)
                {
                    case MerchantType.Ecommerce:
                        this._AuthorizationGroup.AccountDataSourceCode = AccountDataSourceCode.ManualKeyNoReadCapability;
                        break;

                    case MerchantType.MOTO:
                        this._AuthorizationGroup.AccountDataSourceCode = AccountDataSourceCode.ManualKeyNoReadCapability;
                        break;

                    case MerchantType.Retail:
                        this._AuthorizationGroup.AccountDataSourceCode = AccountDataSourceCode.ManualKeyTrack2Capable;
                        break;
                }
            }
        }

        protected virtual void SetIndustryCode()
        {
            if(this._Merchant.MerchantType == MerchantType.Retail)
            {
                this._AuthorizationGroup.IndustryCode = IndustryCode.Retail;
            }
            else
            {
                this._AuthorizationGroup.IndustryCode = IndustryCode.DirectMarketing;
            }
        }

        protected virtual void SetCardholderIdCode()
        {
            //set track 2 read
            if(this._Transaction.TransCode == TransactionCode.CardNotPresent)
            {
                this._AuthorizationGroup.CardholderIdentificationCode = CardholderIDCode.CardNotPresent;
            }
            else if(this._Transaction.TransCode == TransactionCode.Purchase)
            {
                //// when the card track data is available then it should be card pre
                if (!string.IsNullOrEmpty(this._Transaction.Track2Data) || !string.IsNullOrEmpty(this._Transaction.Track1Data))
                {
                    this._AuthorizationGroup.CardholderIdentificationCode = CardholderIDCode.CardHolderSignature;
                }
                else
                {
                    this._AuthorizationGroup.CardholderIdentificationCode = CardholderIDCode.CardPresent;
                }
            }
            else
            {
                //we're prolly in here because we're doing an auth reversal
                //so, we'll go off of merchant classification
                if(this._Merchant.MerchantType == MerchantType.Retail)
                {
                    this._AuthorizationGroup.CardholderIdentificationCode = CardholderIDCode.CardHolderSignature;
                }
                else
                {
                    this._AuthorizationGroup.CardholderIdentificationCode = CardholderIDCode.CardNotPresent;
                }
            }
        }

        public virtual void SetGroup3Field(G3 field)
        {
            if (field == null)
                throw new ArgumentNullException("G3 Field parameter is null");

            this._GroupIIIFields[field.G3VersionNumber.GetHashCode()] = field;
        }

        public virtual string ToRequestString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(this._AuthorizationGroup.ToRequestString());

            for (int i = 0; i < this._GroupIIIFields.Length; i++)
            {
                if (this._GroupIIIFields[i] != null)
                {
                    sb.Append(this._GroupIIIFields[i].ToRequestString());
                }
            }

            //gotta remove the last GS (group separator) from request string 
            sb.Remove(sb.Length - 1, 1);

            sb.Append(Group1080.ETX);

            char lrc = Convert.ToChar((CalculateLRC(sb.ToString())));

            string request = Group1080.STX + sb.ToString() + lrc;

            return request;
        }

        private static byte CalculateLRC(byte[] ba, int offset, int length)
        {
            byte lrc = 0x0; for (int i = offset; i < length; i++)
                lrc ^= ba[i]; return lrc;
        }

        private static byte CalculateLRC(string s, int offset, int length)
        {
            byte[] b = Encoding.ASCII.GetBytes(s);
            byte l = CalculateLRC(b, offset, length); return l;
        }

        public static byte CalculateLRC(string s)
        {
            byte l = CalculateLRC(s, 0, s.Length);
            return l;
        }

        public virtual G3v027 GetG3V027()
        {
            G3v027 g3v027 = new G3v027();
            g3v027.CardDataInputCapability = Tsys.Sierra1080.Fields.CardDataInputCapability.Manual;
            g3v027.CardAuthenticationCapability = Tsys.Sierra1080.Fields.CardAuthenticationCapability.NoElectronicAuthentication;
            g3v027.CardCaptureCapability = Tsys.Sierra1080.Fields.CardCaptureCapability.CardCapture;
            g3v027.TerminalOperatingEnv = Tsys.Sierra1080.Fields.TerminalOperatingEnv.NoTerminal;
            g3v027.CardHolderPresentData = Tsys.Sierra1080.Fields.CardHolderPresentData.NotPresentECommerce;
            g3v027.CardPresentData = Tsys.Sierra1080.Fields.CardPresentData.NotPresent;
            g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.Ecommerce;
            g3v027.CardHolderAuthenticationMethod = Tsys.Sierra1080.Fields.CardHolderAuthenticationMethod.NotAuthenticated;
            g3v027.CardHolderAuthenticationEntity = Tsys.Sierra1080.Fields.CardHolderAuthenticationEntity.NotAuthenticated;
            g3v027.CardDataOutputCapability = Tsys.Sierra1080.Fields.CardDataOutputCapability.None;
            g3v027.TerminalDataOutputCapability = Tsys.Sierra1080.Fields.TerminalDataOutputCapability.None;
            g3v027.PinCaptureCapability = Tsys.Sierra1080.Fields.PINCaptureCapability.NoPIN;

            //Only Difference for MOTO and Ecommerce is CardHolderPresentData.
            switch (_Merchant.MerchantType)
            {
                case MerchantType.Ecommerce:
                    g3v027.CardHolderPresentData = CardHolderPresentData.NotPresentECommerce;
                    if (_Transaction.IsRecurring)
                    {
                        g3v027.CardHolderPresentData = CardHolderPresentData.NotPresentStanding;
                        g3v027.CardCaptureCapability = CardCaptureCapability.NoCapture;
                    }
                    break;

                case MerchantType.MOTO:
                    g3v027.CardHolderPresentData = Tsys.Sierra1080.Fields.CardHolderPresentData.NotPresent;
                    g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.ManualInput;
                    if (_Transaction.IsRecurring)
                    {
                        g3v027.CardHolderPresentData = CardHolderPresentData.NotPresentStanding;
                        g3v027.CardCaptureCapability = CardCaptureCapability.NoCapture;
                    }
                    break;

                case MerchantType.Retail:
                    g3v027.CardDataInputCapability = Fields.CardDataInputCapability.KeyEntry;
                    g3v027.TerminalOperatingEnv = Fields.TerminalOperatingEnv.OnCardAccPremisesAttended;
                    g3v027.CardHolderPresentData = Fields.CardHolderPresentData.Present;
                    g3v027.CardPresentData = Fields.CardPresentData.Present;
                    g3v027.CardDataInputMode = Fields.CardDataInputMode.KeyEntered;
                    if (_Transaction.IsRecurring)
                    {
                        g3v027.CardHolderPresentData = CardHolderPresentData.NotPresentStanding;
                    }
                    break;
            }

            return g3v027;

        }

        /*
         *Use this method only for Plexus. 
         */
        public virtual G3v027 GetPlexusG3V027(CardType cardType)
        {
            G3v027 g3v027 = new G3v027();
            g3v027.CardDataInputCapability = Tsys.Sierra1080.Fields.CardDataInputCapability.KeyEntry;
            g3v027.CardAuthenticationCapability = Tsys.Sierra1080.Fields.CardAuthenticationCapability.NoElectronicAuthentication;
            g3v027.CardCaptureCapability = Tsys.Sierra1080.Fields.CardCaptureCapability.NoCapture;
            g3v027.TerminalOperatingEnv = Tsys.Sierra1080.Fields.TerminalOperatingEnv.OffCardAccPremisesUnattended;
            g3v027.CardHolderPresentData = Tsys.Sierra1080.Fields.CardHolderPresentData.NotPresentECommerce;
            g3v027.CardPresentData = Tsys.Sierra1080.Fields.CardPresentData.NotPresent;

            if (cardType == CardType.CT_305_MasterCard_05_16 || cardType == CardType.CT_305_MasterCard_36_16){
                g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.Ecommerce;
            }
            else if (cardType == CardType.CT_307_AMEX_03_15)
            {
                g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.ManualWithCID;
            }
            else
            {
                g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.KeyEntered;
            }

            g3v027.CardHolderAuthenticationMethod = Tsys.Sierra1080.Fields.CardHolderAuthenticationMethod.NotAuthenticated;
            g3v027.CardHolderAuthenticationEntity = Tsys.Sierra1080.Fields.CardHolderAuthenticationEntity.NotAuthenticated;
            g3v027.CardDataOutputCapability = Tsys.Sierra1080.Fields.CardDataOutputCapability.None;
            g3v027.TerminalDataOutputCapability = Tsys.Sierra1080.Fields.TerminalDataOutputCapability.None;
            g3v027.PinCaptureCapability = Tsys.Sierra1080.Fields.PINCaptureCapability.NoPIN;

            //Only Difference for MOTO and Ecommerce is CardHolderPresentData.
            switch (_Merchant.MerchantType)
            {
                case MerchantType.Ecommerce:
                    g3v027.CardHolderPresentData = CardHolderPresentData.NotPresentECommerce;
                    if (_Transaction.IsRecurring)
                    {
                        g3v027.CardHolderPresentData = CardHolderPresentData.NotPresentStanding;
                        g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.KeyEntered;
                    }
                    break;
            }

            return g3v027;

        }

        public virtual G3v027 GetG3V027(CardType cardType)
        {
            G3v027 g3v027 = new G3v027();
            g3v027.CardDataInputCapability = Tsys.Sierra1080.Fields.CardDataInputCapability.KeyEntry;
            g3v027.CardAuthenticationCapability = Tsys.Sierra1080.Fields.CardAuthenticationCapability.NoElectronicAuthentication;
            g3v027.CardCaptureCapability = Tsys.Sierra1080.Fields.CardCaptureCapability.NoCapture;
            g3v027.TerminalOperatingEnv = Tsys.Sierra1080.Fields.TerminalOperatingEnv.OffCardAccPremisesUnattended;
            g3v027.CardHolderPresentData = Tsys.Sierra1080.Fields.CardHolderPresentData.NotPresentECommerce;
            g3v027.CardPresentData = Tsys.Sierra1080.Fields.CardPresentData.NotPresent;
            g3v027.GetG3V027CardDataInputMode(g3v027, cardType);

            g3v027.CardHolderAuthenticationMethod = Tsys.Sierra1080.Fields.CardHolderAuthenticationMethod.NotAuthenticated;
            g3v027.CardHolderAuthenticationEntity = Tsys.Sierra1080.Fields.CardHolderAuthenticationEntity.NotAuthenticated;
            g3v027.CardDataOutputCapability = Tsys.Sierra1080.Fields.CardDataOutputCapability.None;
            g3v027.TerminalDataOutputCapability = Tsys.Sierra1080.Fields.TerminalDataOutputCapability.None;
            g3v027.PinCaptureCapability = Tsys.Sierra1080.Fields.PINCaptureCapability.NoPIN;

            //Only Difference for MOTO and Ecommerce is CardHolderPresentData.
            g3v027.GetG3V027CardHolderPresentData(g3v027, _Merchant, _Transaction);
            return g3v027;
        }
    }
}
