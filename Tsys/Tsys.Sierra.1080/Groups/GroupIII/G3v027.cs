using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1080.Fields;
using Tsys.Sierra1080.Merchant;
using Tsys.Sierra1080.Transaction;

namespace Tsys.Sierra1080.Groups.GroupIII
{
    /// <summary>
    /// POS data code - The POS data code is a fixed string of 12 characters S1 to 
    /// S12 that indicate the condition of the POS device at the time of transaction. 
    /// see section 5.142
    /// </summary>
    public class G3v027 : G3
    {
        private CardDataInputCapability _CardDataInputCapability = CardDataInputCapability.NotSet;
        private CardAuthenticationCapability _CardAuthenticationCapability = CardAuthenticationCapability.NotSet;
        private CardCaptureCapability _CardCaptureCapability = CardCaptureCapability.NotSet;
        private TerminalOperatingEnv _TerminalOperatingEnv = TerminalOperatingEnv.NotSet;
        private CardHolderPresentData _CardHolderPresentData = CardHolderPresentData.NotSet;
        private CardPresentData _CardPresentData = CardPresentData.NotSet;
        private CardDataInputMode _CardDataInputMode = CardDataInputMode.NotSet;
        private CardHolderAuthenticationMethod _CardHolderAuthenticationMethod = CardHolderAuthenticationMethod.NotSet;
        private CardHolderAuthenticationEntity _CardHolderAuthenticationEntity = CardHolderAuthenticationEntity.NotSet;
        private CardDataOutputCapability _CardDataOutputCapability = CardDataOutputCapability.NotSet;
        private TerminalDataOutputCapability _TerminalDataOutputCapability = TerminalDataOutputCapability.NotSet;
        private PINCaptureCapability _PinCaptureCapability = PINCaptureCapability.NotSet;

        public G3v027()
            : base()
        {
            this._G3VersionNumber = GroupIII.G3VersionNumber.TwentySeven;
            this._VersionNumber = "027";
        }

        #region Properties

        public CardDataInputCapability CardDataInputCapability
        {
            get
            {
                return this._CardDataInputCapability;
            }
            set
            {
                this._CardDataInputCapability = value;
            }
        }

        public CardAuthenticationCapability CardAuthenticationCapability
        {
            get
            {
                return this._CardAuthenticationCapability;
            }
            set
            {
                this._CardAuthenticationCapability = value;
            }
        }

        public CardCaptureCapability CardCaptureCapability
        {
            get
            {
                return this._CardCaptureCapability;
            }
            set
            {
                this._CardCaptureCapability = value;
            }
        }

        public TerminalOperatingEnv TerminalOperatingEnv
        {
            get
            {
                return this._TerminalOperatingEnv;
            }
            set
            {
                this._TerminalOperatingEnv = value;
            }
        }

        public CardHolderPresentData CardHolderPresentData
        {
            get
            {
                return this._CardHolderPresentData;
            }
            set
            {
                this._CardHolderPresentData = value;
            }
        }

        public CardPresentData CardPresentData
        {
            get
            {
                return this._CardPresentData;
            }
            set
            {
                this._CardPresentData = value;
            }
        }

        public CardDataInputMode CardDataInputMode
        {
            get
            {
                return this._CardDataInputMode;
            }
            set
            {
                this._CardDataInputMode = value;
            }
        }

        public CardHolderAuthenticationMethod CardHolderAuthenticationMethod
        {
            get
            {
                return this._CardHolderAuthenticationMethod;
            }
            set
            {
                this._CardHolderAuthenticationMethod = value;
            }
        }

        public CardHolderAuthenticationEntity CardHolderAuthenticationEntity
        {
            get
            {
                return this._CardHolderAuthenticationEntity;
            }
            set
            {
                this._CardHolderAuthenticationEntity = value;
            }
        }

        public CardDataOutputCapability CardDataOutputCapability
        {
            get
            {
                return this._CardDataOutputCapability;
            }
            set
            {
                this._CardDataOutputCapability = value;
            }
        }

        public TerminalDataOutputCapability TerminalDataOutputCapability
        {
            get
            {
                return this._TerminalDataOutputCapability;
            }
            set
            {
                this._TerminalDataOutputCapability = value;
            }
        }

        public PINCaptureCapability PinCaptureCapability
        {
            get
            {
                return this._PinCaptureCapability;
            }
            set
            {
                this._PinCaptureCapability = value;
            }
        }

        #endregion

        public override void Validate()
        {
            //TO DO: validate according to specs in section 4.2.23
            //no need to validate as the values are hardcoded.
        }

        public override string ToRequestString()
        {
            Validate();

            StringBuilder sb = new StringBuilder();

            sb.Append(this._VersionNumber);

            sb.Append((char)this._CardDataInputCapability.GetHashCode());
            sb.Append((char)this._CardAuthenticationCapability.GetHashCode());
            sb.Append((char)this._CardCaptureCapability.GetHashCode());
            sb.Append((char)this._TerminalOperatingEnv.GetHashCode());
            sb.Append((char)this._CardHolderPresentData.GetHashCode());
            sb.Append((char)this._CardPresentData.GetHashCode());
            sb.Append((char)this._CardDataInputMode.GetHashCode());
            sb.Append((char)this._CardHolderAuthenticationMethod.GetHashCode());
            sb.Append((char)this._CardHolderAuthenticationEntity.GetHashCode());
            sb.Append((char)this._CardDataOutputCapability.GetHashCode());
            sb.Append((char)this._TerminalDataOutputCapability.GetHashCode());
            sb.Append((char)this._PinCaptureCapability.GetHashCode());
            sb.Append(GS);

            return sb.ToString();
        }

        public void GetG3V027CardHolderPresentData(G3v027 g3v027, ITASMerchant merchant, ITASTransaction transaction)
        {
            switch (merchant.MerchantType)
            {
                case MerchantType.Ecommerce:
                    g3v027.CardHolderPresentData = CardHolderPresentData.NotPresentECommerce;
                    if (transaction.IsRecurring)
                    {
                        g3v027.CardHolderPresentData = CardHolderPresentData.NotPresentStanding;
                        g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.KeyEntered;
                    }
                    break;

                case MerchantType.MOTO:
                    g3v027.CardHolderPresentData = Tsys.Sierra1080.Fields.CardHolderPresentData.NotPresent;
                    g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.ManualInput;
                    if (transaction.IsRecurring)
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
                    if (transaction.IsRecurring)
                    {
                        g3v027.CardHolderPresentData = CardHolderPresentData.NotPresentStanding;
                    }
                    break;
            }
        }

        public void GetG3V027CardDataInputMode(G3v027 g3v027, CardType cardType)
        {

            switch (cardType)
            {
                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_36_16:
                    g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.Ecommerce;
                    break;
                case CardType.CT_307_AMEX_03_15:
                    g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.ManualWithCID;
                    break;
                default:
                    g3v027.CardDataInputMode = Tsys.Sierra1080.Fields.CardDataInputMode.KeyEntered;
                    break;
            }
        }
    }
}
