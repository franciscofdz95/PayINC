using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tsys.Sierra1081.Merchants;
using Tsys.Sierra1081.Transactions;

namespace Tsys.Sierra1081.Records.ODG
{
    public enum CardDataInputCapability : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 Unknown, data not available
        /// </summary>
        Unknown = 48,

        /// <summary>
        /// 1 Manual, no terminal
        /// </summary>
        Manual = 49,

        /// <summary>
        /// 2 Magnetic stripe reader capability
        /// </summary>
        MagneticStripe = 50,

        /// <summary>
        /// 3 Bar code/Payment code
        /// </summary>
        Barcode = 51,

        /// <summary>
        /// 4 Optical character reader capability, [MC]
        /// </summary>
        OpticalCharReader = 52,

        /// <summary>
        /// 5 Integrated circuit card (ICC) capability
        /// </summary>
        ICC = 53,

        /// <summary>
        /// 6 Key entry only capability
        /// </summary>
        KeyEntry = 54,

        /// <summary>
        /// A PAN auto-entry via contactless magnetic stripe
        /// </summary>
        PANAutoEntry = 65,

        /// <summary>
        /// B Magnetic stripe reader and key entry capability
        /// </summary>
        MagStripeKeyEntry = 66,

        /// <summary>
        /// C Magnetic stripe reader, ICC, and key entry capability
        /// </summary>
        MagStripeICCKeyEntry = 67,

        /// <summary>
        /// D Magnetic stripe reader and ICC capability
        /// </summary>
        MagStripeICC = 68,

        /// <summary>
        /// E ICC and key entry capability
        /// </summary>
        ICCKeyEntry = 69,

        /// <summary>
        /// H ICC Reader and contactless capability
        /// </summary>
        ICCContactless = 72,

        /// <summary>
        /// M PAN auto-entry via contactless Chip Card
        /// </summary>
        PANAutoEntryChipCard = 77,

        /// <summary>
        /// V Other capability, [MC]
        /// </summary>
        Other = 86,

        /// <summary>
        /// X Magnetic stripe signature, [AX]
        /// </summary>
        MagStripeSignature = 88,
    }

    public enum CardAuthenticationCapability : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 No electronic authentication capability
        /// </summary>
        NoElectronicAuthentication = 48,

        /// <summary>
        /// 1 PIN entry capability
        /// </summary>
        PINEntry = 49,

        /// <summary>
        /// 2 Electronic signature analysis capability, [MC]
        /// </summary>
        ElectronicSignature = 50,

        /// <summary>
        /// 5 Electronic authentication capability is inoperative, [MC]
        /// </summary>
        ElectronicAuthentication = 53,

        /// <summary>
        /// 6 Other,[MC]
        /// </summary>
        Other = 54,

        /// <summary>
        /// 9 Unknown, data not available
        /// </summary>
        Unknown = 57,
    }

    public enum CardCaptureCapability : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 No capture capability
        /// </summary>
        NoCapture = 48,

        /// <summary>
        /// 1 Card capture capability
        /// </summary>
        CardCapture = 49,

        /// <summary>
        /// 9 Unknown, data not available
        /// </summary>
        Unknown = 57,

    }

    public enum TerminalOperatingEnv : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 No terminal used
        /// </summary>
        NoTerminal = 48,

        /// <summary>
        /// 1 On card acceptor premises, attended terminal
        /// </summary>
        OnCardAccPremisesAttended = 49,

        /// <summary>
        /// 2 On card acceptor premises, unattended terminal
        /// </summary>
        OnCardAccPremisesUnattended = 50,

        /// <summary>
        /// 3 Off card acceptor premises, attended terminal
        /// </summary>
        OffCardAccPremisesAttended = 51,

        /// <summary>
        /// 4 Off card acceptor premises, unattended terminal
        /// </summary>
        OffCardAccPremisesUnattended = 52,

        /// <summary>
        /// 5 On cardholder premises, unattended terminal
        /// </summary>
        OnCardHolderPremisesUnattended = 53,

        /// <summary>
        /// 6 Off cardholder premises, unattended terminal, [MC]
        /// </summary>
        OffCardHolderPremisesUnattended = 54,

        /// <summary>
        /// 9 Unknown, data not available
        /// </summary>
        Unknown = 57,

        /// <summary>
        /// M Off card acceptor premises; merchant mobile POS environment, including mPOS [V, MC]
        /// </summary>
        OffCardAccPremisesMerchantPOS = 77,

        /// <summary>
        /// P On card acceptor premises; merchant mobile POS environment, including mPOS [V, MC]
        /// </summary>
        OnCardAccPremisesMerchantPOS = 80,

        /// <summary>
        /// Q Off card acceptor premises; cardholder mobile environment, including home PC, mobile phone, PDA [V, MC]
        /// </summary>
        OffCardAccPremisesCardHolderMobile = 81,

        /// <summary>
        /// R On card acceptor premises; cardholder mobile environment, including home PC, mobile phone, PDA [V, MC]
        /// </summary>
        OnCardAccPremisesCardHolderMobile = 82,

        /// <summary>
        /// S Electronic delivery of product, [AX]
        /// </summary>
        ElectronicDelivery = 83,

        /// <summary>
        /// T Physical delivery of product, [AX]
        /// </summary>
        PhysicalDelivery = 84,

    }

    public enum CardHolderPresentData : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 Cardholder present
        /// </summary>
        Present = 48,

        /// <summary>
        /// 1 Cardholder not present, unspecified reason
        /// </summary>
        NotPresent = 49,

        /// <summary>
        /// 2 Cardholder not present, mail transaction
        /// </summary>
        NotPresentMail = 50,

        /// <summary>
        /// 3 Cardholder not present, phone transaction
        /// </summary>
        NotPresentPhone = 51,

        /// <summary>
        /// 4 Cardholder not present, standing (recurring) transaction
        /// </summary>
        NotPresentStanding = 52,

        /// <summary>
        /// 5 Cardholder not present, electronic commerce
        /// </summary>
        NotPresentECommerce = 53,

        /// <summary>
        /// 8 Not present, recurrent billing
        /// </summary>
        NotPresentRecur = 56,

        /// <summary>
        /// R Recurring purchase transaction (original transaction was token-based with valid cryptogram)
        /// </summary>
        Recurring = 82,

        /// <summary>
        /// P Partial shipment purchase transaction (original transaction was token-based with valid cryptogram)
        /// </summary>
        PartialShipment = 80,
    }

    public enum CardPresentData : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 Card not present
        /// </summary>
        NotPresent = 48,

        /// <summary>
        /// 1 Card present
        /// </summary>
        Present = 49,

        /// <summary>
        /// W Transponder, [AX]
        /// </summary>
        Transponder = 87,

        /// <summary>
        /// X Contactless Chip
        /// </summary>
        Contactless = 88,

        /// <summary>
        /// Z Digital Wallet [AX]
        /// </summary>
        DigitalWallet = 90,
    }

    public enum CardDataInputMode : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 Unspecified, data not available
        /// </summary>
        Unspecified = 48,

        /// <summary>
        /// 1 Manual input, no terminal
        /// </summary>
        ManualInput = 49,

        /// <summary>
        /// 2 Magnetic stripe reader input
        /// </summary>
        MagStripe = 50,

        /// <summary>
        /// 3 Bar code/Payment code
        /// </summary>
        Barcode = 51,

        /// <summary>
        /// 6 Key entered input
        /// </summary>
        KeyEntered = 54,

        /// <summary>
        /// A PAN auth-entry via contactless magnetic stripe
        /// </summary>
        PANAuthEntry = 65,

        /// <summary>
        /// B Magnetic stripe reader input; track data captured and passed unaltered
        /// </summary>
        MagStripeTrackData = 66,

        /// <summary>
        /// C Online Chip
        /// </summary>
        OnlineChip = 67,

        /// <summary>
        /// F Offline Chip
        /// </summary>
        OfflineChip = 70,

        /// <summary>
        /// M PAN auto-entry via contactless chip (EMV Mode)
        /// </summary>
        PANAuthEntryContactlessChip = 77,

        /// <summary>
        /// N Track data read and sent unaltered, chip capable terminal, chip data could not be read
        /// </summary>
        TrackData = 78,

        /// <summary>
        /// P Empty candidate list fallback
        /// </summary>
        EmptyCandidateList = 80,

        /// <summary>
        /// R PAN entry via electronic commerce, including remote chip
        /// </summary>
        PANEntryViaEcomm = 82,

        /// <summary>
        /// S Electronic commerce, no security, channel encrypted, or SET without cardholder certificate, [MC]
        /// </summary>
        Ecommerce = 83,

        /// <summary>
        /// V Manually entered with keyed CID, [AX, JCB Canada]
        /// </summary>
        ManualWithCID = 86,

        /// <summary>
        /// W Swiped transaction with keyed CID, [AX, JCB Canada]
        /// </summary>
        SwipedTransWithCID = 87,

        /// <summary>
        /// X Magnetic stripe signature, [AX, JCB Canada]
        /// </summary>
        MagStripeSignature = 88,

        /// <summary>
        /// Y Magnetic stripe signature with keyed CID, [AX, JCB Canada]
        /// </summary>
        MagStripeSignWithCID = 89,
    }

    public enum CardHolderAuthenticationMethod : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 Not authenticated
        /// </summary>
        NotAuthenticated = 48,

        /// <summary>
        /// 1 PIN
        /// </summary>
        PIN = 49,

        /// <summary>
        /// 2 Electronic signature analysis, [MC]
        /// </summary>
        ElectronicSignAnalysis = 50,

        /// <summary>
        /// 5 Manual signature verification
        /// </summary>
        ManualSignature = 53,

        /// <summary>
        /// 6 Other manual verification (such as driver’s license number)
        /// </summary>
        OtherManualVerify = 54,

        /// <summary>
        /// 9 Unknown, data not available, [MC]
        /// </summary>
        Unknown = 57,

        /// <summary>
        /// S Other systematic verification, [MC]
        /// </summary>
        OtherVerify = 83,

        /// <summary>
        /// T Electronic ticket environment, [AX]
        /// </summary>
        ElectronicTicket = 84,
    }

    public enum CardHolderAuthenticationEntity : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 Not authenticated
        /// </summary>
        NotAuthenticated = 48,

        /// <summary>
        /// 1 ICC – Offline PIN
        /// </summary>
        ICC = 49,

        /// <summary>
        /// 2 Card acceptance device (CAD)
        /// </summary>
        CAD = 50,

        /// <summary>
        /// Authorizing agent – Online PIN, [MC]
        /// </summary>
        AuthorizingAgent = 51,

        /// <summary>
        /// Merchant/card acceptor – signature
        /// </summary>
        MerchantCardAcceptor = 52,

        /// <summary>
        /// 5 Other
        /// </summary>
        Other = 53,

        /// <summary>
        /// 9 Unknown; data not available, [MC]
        /// </summary>
        Unknown = 57,
    }

    public enum CardDataOutputCapability : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 Unknown, data not available
        /// </summary>
        Unknown = 48,

        /// <summary>
        /// 1 None
        /// </summary>
        None = 49,

        /// <summary>
        /// 2 Magnetic stripe write, [MC]
        /// </summary>
        MagStripeWrite = 50,

        /// <summary>
        /// 3 ICC
        /// </summary>
        ICC = 51,

        /// <summary>
        /// Other, [MC]
        /// </summary>
        Other = 83,
    }

    public enum TerminalDataOutputCapability : byte
    {
        NotSet = 0,

        /// <summary>
        /// 0 Unknown, data not available
        /// </summary>
        Unknown = 48,

        /// <summary>
        /// 1 None
        /// </summary>
        None = 49,

        /// <summary>
        /// 2 Printing capability only
        /// </summary>
        PrintingCapability = 50,

        /// <summary>
        /// 3 Display capability only
        /// </summary>
        DisplayCapability = 51,

        /// <summary>
        /// 4 Printing and display capability
        /// </summary>
        PrintingAndDisplay = 52,
    }

    public enum PINCaptureCapability
    {
        NotSet = 0,

        /// <summary>
        /// 0 No PIN capture capability
        /// </summary>
        NoPIN = 48,

        /// <summary>
        /// 1 Unknown, data not available
        /// </summary>
        Unknown = 49,

        /// <summary>
        /// 2 Reserved
        /// </summary>
        Reserved1 = 50,

        /// <summary>
        /// 3 Reserved
        /// </summary>
        Reserved2 = 51,

        /// <summary>
        /// 4 PIN capture capability four characters maximum, [MC]
        /// </summary>
        FourCharacters = 52,

        /// <summary>
        /// 5 PIN capture capability five characters maximum, [MC]
        /// </summary>
        FiveCharacters = 53,

        /// <summary>
        /// 6 PIN capture capability six characters maximum, [MC]
        /// </summary>
        SixCharacters = 54,

        /// <summary>
        /// 7 PIN capture capability seven characters maximum,[MC]
        /// </summary>
        SevenCharacters = 55,

        /// <summary>
        /// 8 PIN capture capability eight characters maximum, [MC]
        /// </summary>
        EightCharacters = 56,

        /// <summary>
        /// 9 PIN capture capability nine characters maximum, [MC]
        /// </summary>
        NineCharacters = 57,

        /// <summary>
        /// A PIN capture capability ten characters maximum, [MC]
        /// </summary>
        TenCharacters = 65,

        /// <summary>
        /// B PIN capture capability eleven characters maximum, [MC]
        /// </summary>
        ElevenCharacters = 66,

        /// <summary>
        /// C PIN capture capability twelve characters maximum, [MC]
        /// </summary>
        TwelveCharacters = 67,

    }

    public class ODG32 : OptionalDataGroup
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

        //_POSData is a pass through string for setting the ODG32 string
        private string _POSData = string.Empty;

        public ODG32()
        {
            this._ODGType = ODG.ODG_32;
        }

        public ODG32(string posData)
        {
            this._ODGType = ODG.ODG_32;
            if (string.IsNullOrWhiteSpace(posData))
            {
                //throw an exception if the pos Data is an empty string or null
                throw new OptionalDataGroupException("Invalid ODG 32: No POS Data to set for ODG32.");
            }

            if (posData.Length > 12)
            {
                posData = posData.Substring(0, 12);
            }

            if (posData.Length != 12)
            {
                //if the pos Data is less than 12 then we don't have all the attributes we need
                //so...ya know...we need to throw another exception....no soup for you!
                throw new OptionalDataGroupException("Invalid ODG 32: ODG 32 must be 12 characters");
            }

            //verified that the order of each POS attribute matches the order set in authorization.
            //you can check Tsys.Sierra1080.Groups.GroupIII.G3v027.ToRequestString() if you don't believe me
            this._POSData = posData;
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

        public override string ToString()
        {
            //if the user called the constructor with the POSData param, then we'll use the 
            //_POSData attribute set in the constructor
            if(!string.IsNullOrWhiteSpace(this._POSData))
            {
                return this._POSData;
            }

            Validate();

            StringBuilder sb = new StringBuilder();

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

            if(sb.Length != 12)
                throw new OptionalDataGroupException("Invalid ODG 32: ODG 32 must be 12 characters");

            return sb.ToString();
        }

        private void Validate()
        {
            if(this._CardDataInputCapability == CardDataInputCapability.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Card Data Input Capability in ODG 32: Not Set");
            }

            if (this._CardAuthenticationCapability == Records.ODG.CardAuthenticationCapability.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Card Authentication Capability in ODG 32: Not Set");
            }

            if (this._CardCaptureCapability == Records.ODG.CardCaptureCapability.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Card Capture Capability in ODG 32: Not Set");
            }

            if (this._TerminalOperatingEnv == Records.ODG.TerminalOperatingEnv.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Terminal Operating Environment in ODG 32: Not Set");
            }

            if (this._CardHolderPresentData == Records.ODG.CardHolderPresentData.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Card Holder Present Data in ODG 32: Not Set");
            }

            if (this._CardPresentData == Records.ODG.CardPresentData.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Card Present Data in ODG 32: Not Set");
            }

            if (this._CardDataInputMode == Records.ODG.CardDataInputMode.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Card Data Input Mode in ODG 32: Not Set");
            }

            if (this._CardHolderAuthenticationMethod == Records.ODG.CardHolderAuthenticationMethod.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Card Holder Authentication Method in ODG 32: Not Set");
            }

            if (this._CardHolderAuthenticationEntity == Records.ODG.CardHolderAuthenticationEntity.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Card Holder Authentication Entity in ODG 32: Not Set");
            }

            if (this._CardDataOutputCapability == Records.ODG.CardDataOutputCapability.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Card Data Output Capability in ODG 32: Not Set");
            }

            if (this._TerminalDataOutputCapability == Records.ODG.TerminalDataOutputCapability.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Terminal Data Output Capability in ODG 32: Not Set");
            }

            if (this._PinCaptureCapability == PINCaptureCapability.NotSet)
            {
                throw new OptionalDataGroupException("Invalid Pin Capture Capability in ODG 32: Not Set");
            }
        }

        public void GetODG32CardHolderPresentData(ODG32 odg32, ITASTransaction transaction)
        {
            switch (transaction.Merchant.Classification)
            {
                case MerchantClassification.ECOMMERCE:
                    odg32.CardHolderPresentData = CardHolderPresentData.NotPresentECommerce;
                    if (transaction.IsRecurring)
                    {
                        odg32.CardHolderPresentData = CardHolderPresentData.NotPresentStanding;
                        odg32.CardDataInputMode = CardDataInputMode.KeyEntered;
                    }
                    break;

                case MerchantClassification.MOTO:
                    odg32.CardHolderPresentData = CardHolderPresentData.NotPresent;
                    odg32.CardDataInputMode = CardDataInputMode.ManualInput;
                    if (transaction.IsRecurring)
                    {
                        odg32.CardHolderPresentData = CardHolderPresentData.NotPresentStanding;
                        odg32.CardCaptureCapability = CardCaptureCapability.NoCapture;
                    }
                    break;

                case MerchantClassification.RETAIL:
                    odg32.CardDataInputCapability = CardDataInputCapability.KeyEntry;
                    odg32.TerminalOperatingEnv = TerminalOperatingEnv.OnCardAccPremisesAttended;
                    odg32.CardHolderPresentData = CardHolderPresentData.Present;
                    odg32.CardPresentData = CardPresentData.Present;
                    odg32.CardDataInputMode = CardDataInputMode.KeyEntered;
                    if (transaction.IsRecurring)
                    {
                        odg32.CardHolderPresentData = CardHolderPresentData.NotPresentStanding;
                    }
                    break;
            }
        }

        public void GetODG32CardDataInputMode(ODG32 odg32, CardType cardType)
        {

            switch (cardType)
            {
                case CardType.CT_305_MasterCard_05_16:
                case CardType.CT_305_MasterCard_36_16:
                    odg32.CardDataInputMode = CardDataInputMode.Ecommerce;
                    break;
                case CardType.CT_307_AMEX_03_15:
                    odg32.CardDataInputMode = CardDataInputMode.ManualWithCID;
                    break;
                default:
                    odg32.CardDataInputMode = CardDataInputMode.KeyEntered;
                    break;
            }
        }

    }
}
