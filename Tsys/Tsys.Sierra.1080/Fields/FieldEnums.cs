using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsys.Sierra1080.Fields
{
    /// <summary>
    /// Transaction code, see section 5.189
    /// </summary>
    public enum TransactionCode
    {
        NotSet = 0,

        /// <summary>
        /// 54 Purchase - Standard Authorization Request. For retail
        /// </summary>
        Purchase = 1,

        /// <summary>
        /// 56 Card Not Present. Used primarily in Direct Marketing, 
        /// Mail, and Telephone Order Environments
        /// </summary>
        CardNotPresent = 3,

        /// <summary>
        /// 58 Card Authentication. To determine if an account is open 
        /// for use or to verify cardholder information. Transaction 
        /// amounts must be zero filled. AVS and CVV2 may be attempted. 
        /// (Visa, MasterCard, American Express, Discover, PayPal only
        /// </summary>
        CardAuthentication = 5,

        /// <summary>
        /// 59 Online Authorization Reversal. Used to reverse a completed 
        /// credit authorization prior to batch settlement.
        /// </summary>
        OnlineAuthReversal = 6,

        /// <summary>
        ///Credit Transaction after settlement. 
        ///CR
        /// </summary>
        Credit = 8,

    }

    /// <summary>
    /// industry code, see section 5.101 
    /// </summary>
    public enum IndustryCode
    {
        /// <summary>
        /// 0 Cardholder present
        /// </summary>
        Unknown = 48,

        /// <summary>
        /// A Auto Rental
        /// </summary>
        AutoRental = 65,

        /// <summary>
        /// B Bank/Financial Institution
        /// </summary>
        FinancialInstitution = 66,

        /// <summary>
        /// D Direct Marketing
        /// </summary>
        DirectMarketing = 68,

        /// <summary>
        /// F Food/Restaurant
        /// </summary>
        Restaurant = 70,

        /// <summary>
        /// G Grocery Store/Supermarket
        /// </summary>
        GroceryStore = 71,

        /// <summary>
        /// H Hotel
        /// </summary>
        Hotel = 72,

        /// <summary>
        /// L Limited Amount Terminal
        /// </summary>
        LimitedAmtTerminal = 76,

        /// <summary>
        /// O Oil Company/Automated Fueling System
        /// </summary>
        OilFueling = 79,

        /// <summary>
        /// P Passenger Transport
        /// </summary>
        PassengerTransport = 80,

        /// <summary>
        /// R Retail
        /// </summary>
        Retail = 82,
    }
    
    /// <summary>
    /// requested authorization characteristics indicator (ACI), see section 5.149
    /// </summary>
    public enum RequestedACI
    {
        /// <summary>
        /// N Device is not CPS capable
        /// </summary>
        Not_CPS_Capable = 78,

        /// <summary>
        /// Y Device is CPS capable
        /// </summary>
        CPS_Capable = 89,

        /// <summary>
        /// P CPS Capable - Manually Keyed Hotel/Lodging transaction or 
        /// Preferred Customer Authorization Request for Hotel, Auto
        /// Rental, and Passenger Transport Industries.
        /// </summary>
        Manual_CPS_Capable = 80,

        /// <summary>
        /// I CPS Capable - Incremental Authorization Request
        /// </summary>
        Incremental_CPS_Capable = 73,

        /// <summary>
        /// R Recurring Payment. No AVS required
        /// </summary>
        Recurring = 82,


    }

    /// <summary>
    /// cardholder identification code, see section 5.51
    /// </summary>
    public enum CardholderIDCode
    {
        //A Personal Identification Number - 23-character static key
        //(non-USA)
        //B PIN at Automated Dispensing Machine - 32-character static key
        //C Self-Service Limited Amount Terminal (No ID method
        //available)
        //D Self-Service Terminal (No ID method available)
        //E Customer Activated Automated Fuel Dispenser (No ID method
        //available)
        //F PIN Authentication by ICC (Offline PIN authentication for
        //debit and credit chip card transactions)
        //If F is sent then Cardholder Identification Data does not need
        //to be sent in the transaction
        //G Clear Text PIN
        //J PIN at Automated Dispensing Machine 32-character DUK/PT
        //K Personal Identification Number 32-character DUK/PT (Online
        //PIN authentication for debit and credit transactions)
        //M Card Present: Unable to read Mag stripe, sending Address
        //Verification Data
        //N Card Not Present: Includes e-Commerce and Full Address
        //Verification Data
        //P No CVM Required (only valid on EMV contact and EMV mode
        //contactless transactions)
        //R Reserved internal use only
        //S Personal Identification Number - 32-character static key
        //T Reserved internal use only
        //Z Cardholder Signature - Terminal has a PIN pad
        //@ Cardholder Signature - No PIN pad available
        //1-8 Reserved internal use only
        //0,9, H, I, L, O, Q, U-Y Reserved for future use

        /// <summary>
        /// M Card Present: Unable to read Mag stripe, sending Address Verification Data
        /// </summary>
        CardPresent = 77,

        /// <summary>
        /// N Card Not Present: Includes e-Commerce and Full Address Verification Data
        /// </summary>
        CardNotPresent = 78,

        /// <summary>
        /// @ Cardholder Signature - No PIN pad available
        /// </summary>
        CardHolderSignature = 64,

        /// <summary>
        /// Z Cardholder Signature - Terminal has a PIN pad
        /// </summary>
        TerminalCardHolderSignature = 90,
    }

    /// <summary>
    /// Account data source code, see section 5.1
    /// </summary>
    public enum AccountDataSourceCode
    {
        //A Bar code/Payment code read
        //D Full magnetic stripe read and transmit, Track two
        //G Chip Card Read Data (CCPS)
        //H Full magnetic stripe read and transmit, Track one
        //P Manually keyed, Chip Card read capable terminal
        //Q Proximity payment device using track data rules (transmit
        //only Track two to Sierra)
        //R Proximity payment device using EMV-Chip data rules
        //S Full magnetic stripe read (Track two only), Chip Card capable
        //terminal
        //T Manually keyed, Track two capable
        //X Manually keyed, Track one capable
        //@ Manually keyed, terminal has no card reading capability
        //E-F, I-O Reserved for Asia/Pacific Region
        //W Chip Card transaction processed as magnetic stripe due to the
        //terminal application not having any EMV applications in
        //common with the chip card.
        //Z Chip Card transaction processed as magnetic stripe from a
        //chip capable terminal, due to card or terminal failure
        //U-V, Y, 1-9 Reserved for future use

        /// <summary>
        /// D Full magnetic stripe read and transmit, Track two
        /// </summary>
        TrackTwoRead = 68,

        /// <summary>
        /// H Full magnetic stripe read and transmit, Track one
        /// </summary>
        TrackOneRead = 72,

        /// <summary>
        /// T Manually keyed, Track two capable
        /// </summary>
        ManualKeyTrack2Capable = 84,

        /// <summary>
        /// X Manually keyed, Track one capable
        /// </summary>
        ManualKeyTrack1Capable = 88,

        /// <summary>
        /// @ Manually keyed, terminal has no card reading capability
        /// </summary>
        ManualKeyNoReadCapability = 64,
    }

    /// <summary>
    /// MOTO/e-Commerce indicator
    /// This field contains a one-character transaction indicator identifying 
    /// the type of transaction being authorized. see section 5.133
    /// </summary>
    public enum MotoEcommIndicator
    {
        /// <summary>
        /// SPACE Not a Mail/Telephone Order Transaction
        /// </summary>
        NonMoto = 32,

        /// <summary>
        /// 1 One Time Occurrence of a Mail/Telephone Order Transaction
        /// </summary>
        OneTimeMoto = 49,

        /// <summary>
        /// 2 Recurring Mail/Telephone Order Transaction
        /// </summary>
        RecurringMoto = 50,

        /// <summary>
        /// 3 Installment Payment of a Mail/Telephone Order Transaction
        /// </summary>
        InstallmentMoto = 51,

        /// <summary>
        /// 4 Unknown Classification
        /// </summary>
        UnknownClassification = 52,

        /// <summary>
        /// 5 Secure Electronic Commerce Transaction 3-D Secure (Visa Only) and 
        /// Electronic Commerce Transaction (MasterCard Online Checkout Service)
        /// </summary>
        SecureEcomm = 53,

        /// <summary>
        /// 6 Non-authenticated security transaction at a 3-D Secure -capable
        /// merchant, and merchant attempted to authenticate the cardholder
        /// using 3-D Secure.
        /// </summary>
        NonAuthenticated3DSecure = 54,

        /// <summary>
        /// 7 Non-authenticated Security Transaction, such as a Channel -
        /// Encrypted Transaction (for example, SSL, DES, or RSA)
        /// </summary>
        NonAuthenticatedSecureChannel = 55,

        /// <summary>
        /// 8 Non-secure e-Commerce Transaction
        /// </summary>
        NonSecureEcomm = 56,

        /// <summary>
        /// R First recurring SecureCode Phone Order transaction
        /// </summary>
        FirstRecurringSecureCode = 82,

        /// <summary>
        /// T Single nonrecurring SecureCode Phone Order transaction
        /// </summary>
        NonRecurringSecureCode = 84,

    }

    /// <summary>
    /// UCAF collection indicator. This field indicates merchant’s support and 
    /// usage of UCAF. see section 5.198
    /// </summary>
    public enum UCAFIndicator
    {
        /// <summary>
        /// 0 UCAF not supported by merchant’s Web site
        /// </summary>
        NotSupported = 48,

        /// <summary>
        /// 1 UCAF supported by merchant’s Web site. UCAF 
        /// data may be available.
        /// </summary>
        Supported = 49,

        /// <summary>
        /// 2 UCAF data was populated
        /// </summary>
        DataPopulated = 50,

        /// <summary>
        /// 5 Issuer risk based decisioning
        /// </summary>
        IssuerRisk = 53,

        /// <summary>
        /// 6 Merchant risk based decisioning
        /// </summary>
        MerchantRisk = 54,

    }

    #region POS Data

    /// <summary>
    /// 5.142 POS data code - Table 5.51 Subfield 1: Terminal data - card data input capability
    /// </summary>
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

    /// <summary>
    /// 5.142 POS data code - Table 5.52 Subfield 2: terminal data - cardholder authentication capability
    /// </summary>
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

    /// <summary>
    /// 5.142 POS data code - Table 5.53 Subfield 3: terminal data - card capture capability
    /// </summary>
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

    /// <summary>
    /// 5.142 POS data code - Table 5.54 Subfield 4: terminal operating environment
    /// </summary>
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

    /// <summary>
    /// 5.142 POS data code - Table 5.55 Subfield 5: cardholder present data
    /// </summary>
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

    /// <summary>
    /// 5.142 POS data code - Table 5.56 Subfield 6: card present data
    /// </summary>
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

    /// <summary>
    /// 5.142 POS data code - Table 5.57 Subfield 7: card data - input mode
    /// </summary>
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

    /// <summary>
    /// 5.142 POS data code - Table 5.58 Subfield 8: cardholder authentication method
    /// </summary>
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

    /// <summary>
    /// 5.142 POS data code - Table 5.59 Subfield 9: cardholder authentication entity
    /// </summary>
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
        /// 3 Authorizing agent – Online PIN, [MC]
        /// </summary>
        AuthorizingAgent = 51,

        /// <summary>
        /// 4 Merchant/card acceptor – signature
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

    /// <summary>
    /// 5.142 POS data code - Table 5.60 Subfield 10: card data output capability
    /// </summary>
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

    /// <summary>
    /// 5.142 POS data code - Table 5.61 Subfield 11: terminal data output capability
    /// </summary>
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


    /// <summary>
    /// 5.142 POS data code - Table 5.62 Subfield 12: PIN capture capability
    /// </summary>
    public enum PINCaptureCapability : byte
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

    #endregion

    public enum ReversalCode 
    {
        /// <summary>
        /// 17 Customer directed reversal
        /// </summary>
        CustomerDirected,

        /// <summary>
        /// 32 Partial reversal
        /// </summary>
        Partial,

        /// <summary>
        /// 34 Card not present Suspect Fraud
        /// </summary>
        CNPSuspectFraud,

    }

    /// <summary>
    /// Verification code (CVV2, CVC2, CID) present indicator.
    /// See section 5.201, table 5.82 for more details
    /// </summary>
    public enum CVVPresent
    {
        NotProvided = 0,

        Present = 1,

        Illegible = 2,

        NotPresent = 9,
    }

    /// <summary>
    /// Returned Authorization Characteristics Indicator (ACI).
    /// See section 5.152, table 5.71 for more details
    /// </summary>
    public enum ReturnedACI
    {
        /// <summary>
        /// A CPS qualified
        /// </summary>
        CPSQualified = 65,

        /// <summary>
        ///B Tokenized e-commerce with mobile device
        /// </summary>
        Tokenized_Ecommerce_With_MobileDevice = 66,

        /// <summary>
        ///E CPS qualified and Card Acceptor Data was supplied in the authorization request
        /// </summary>
        CPSQualified_CardAcceptorDataSupplied = 69 ,

        /// <summary>
        ///F CPS qualified for Visa Account Funding Transactions
        /// </summary>
        CPSqualified_VisaAccount_FundingTransactions = 70,

        /// <summary>
        ///I CPS qualified incremental authorization request
        /// </summary>
        CPSQualified_IncrementalAuthRequest = 73,

        /// <summary>
        ///J Card Not Present, Recurring Bill Payment
        /// </summary>
        CardNotPresent_RecurringBillPayment = 74,

        /// <summary>
        ///C CPS qualified for a self-service automated fuel dispense
        /// </summary>
        CPSQualified_SelfServiceAutomatedFuelDispense = 67,
        
        /// <summary>
        ///K CPS qualified and included an address verification request in the authorization request (Unable to read magnetic stripe)
        /// </summary>
        CPSQualified_IncludedAddressVerification_RequestAuthorizationRequest = 75,

        /// <summary>
        ///M Meets national payment service requirements with no addressverification: Direct Marketing
        /// </summary>
        MeetsNationalPaymentServiceRequirements = 77,
        
        /// <summary>
        ///N Not CPS qualified
        /// </summary>
        NotCPSqualified = 78,
        
        /// <summary>
        ///P CPS qualified and accepted for Preferred Customer qualificationor 3D Secure validation failure for T&E transaction
        /// </summary>
        CPSQualified_3DSecureValidationFailure = 80,
        
        /// <summary>
        ///R Recurring or Installment Payments
        /// </summary>
        Recurring_InstallmentPayments = 82,

        /// <summary>
        ///S CPS attempted for Preferred e-Commerce (3D Secure)
        /// </summary>
        CPSAttempted_PreferredECommerce = 83,

        /// <summary>
        ///T Transaction cannot participate in CPS
        /// </summary>
        CPSCannotParticipate = 84,
        
        /// <summary>
        ///U CPS qualified for Preferred e-Commerce (3D Secure)
        /// </summary>
        CPSQualified_PreferredECommerce = 85,
        
        /// <summary>
        ///V CPS qualified and included an address verification request in the authorization request
        /// </summary>
        CPSQualified_IncludedAddressVerification = 86,

        /// <summary>
        ///W CPS qualified for Basic e-Commerce (Non-3D Secure)
        /// </summary>
        CPSQualified_BasicEcommerce = 87,

        /// <summary>
        ///<SPACE> If “Y” sent and transaction not qualified (VAS downgrade)
        /// </summary>
        NotQualified_VASDownGrade = 32,
        
    }


    public enum AuthSourceCode
    {
        /// <summary>
        /// 1 STIP (Stand-In Processing): time-out response
        /// </summary>
        TimeOutResponse = 49,

        /// <summary>
        /// 2 STIP: amount below issuer limit
        /// </summary>
        AmountBelowIssuerLimit = 50,

        /// <summary>
        ///3 STIP: issuer in Suppress Inquiry mode
        /// </summary>
        SuppressInquiryMode = 51,

        /// <summary>
        /// 4 Direct Connect Issuer Generated Response (MasterCard, AmericanExpress), or STIP: issuer unavailable
        /// </summary>
        Issuer_Unavailable = 52,

        /// <summary>
        ///<SPACE> 5 Issuer Generated Response
        /// </summary>
        Issuer_GeneratedResponse = 53,

        /// <summary>
        /// 6 Off line approval, POS device generated
        /// </summary>
        OffLineApproval = 54,

        /// <summary>
        /// 7 Acquirer approval: BASE I unavailable
        /// </summary>
        AcquirerApproval = 55,

        /// <summary>
        /// 8 Acquirer approval of a referral
        /// </summary>
        AcquirerApproval_Referral = 56,

        /// <summary>
        /// 9 Use for non-authorized transactions; such as credit card credits
        /// </summary>
        NonAuthorizedTransaction = 57,

        /// <summary>
        /// D Referral: authorization code manually keyed
        /// </summary>
        Referral = 68,

        /// <summary>
        /// E Off line approval: authorization code manually keyed
        /// </summary>
        OffLineApproval_ManuallyKeyed = 69,

        /// <summary>
        /// F CAFIS Interface Off Line Post-Auth (currently in use by Japan Acquirer Services, JAS)
        /// </summary>
        CAFIS_Interface = 70,

        /// <summary>
        /// G Issuer Approval, Post-Auth
        /// </summary>
        Issuer_Approval = 71,
    }

    public enum AVSResultCode
    {
        /// <summary>
        /// 0 Approved
        /// </summary>
        Approved = 48,

        /// <summary>
        /// A Address Match
        /// </summary>
        AddressMatch = 65,

        /// <summary>
        /// B Address Match
        /// </summary>
        AddressMatch_International = 66,

        /// <summary>
        /// C Serv Unavailable
        /// </summary>
        Serv_Unavailable = 67,

        /// <summary>
        /// D Exact Match international transaction
        /// </summary>
        ExactMatch_International = 68,

        /// <summary>
        /// F Street Address and Postal Code Match. Applies to UK only
        /// </summary>
        ExactMatch_UK = 70,


        /// <summary>
        /// G Ver Unavailable Non US Issuer
        /// </summary>
        Ver_Unavailable_NonUSIssuer = 71,

        /// <summary>
        /// I Ver Unavailable Address information not verified for international transaction
        /// </summary>
        Ver_Unavailable_International = 73,

        /// <summary>
        /// M Street Address match for international transaction
        /// </summary>
        ExactMatch = 77,

        /// <summary>
        /// N No Match
        /// </summary>
        NoMatch = 78,

        /// <summary>
        /// P Zip Match
        /// </summary>
        ZipMatch = 80,

        /// <summary>
        /// R Retry
        /// </summary>
        Retry = 82,

        /// <summary>
        /// S ServUnavailable Service not supported
        /// </summary>
        Serv_Unavailable_ServiceNotSupported = 83,

        /// <summary>
        /// U Ver Unavailable Address unavailable
        /// </summary>
        Ver_Unavilable_AddressUnavailable = 85,

        /// <summary>
        /// W Zip Match - Nine Charechters
        /// </summary>
        ZipMatch_Nine = 87,

        /// <summary>
        /// X Exact match, nine character numeric ZIP
        /// </summary>
        ZIP_ExactMatch_Nine = 88,

        /// <summary>k
        /// Y Exact match, five character numeric ZIP
        /// </summary>
        ZIP_ExactMatch_five = 89,

        /// <summary>
        /// 1 AMEX Cardholder name and ZIP match
        /// </summary>
        AMEX_NameZIP_Match = 49,

        /// <summary>
        /// 2 AMEX Cardholder name, address,and ZIP match
        /// </summary>
        AMEX_NameAddressZIP_Match = 50,

        /// <summary>
        /// 3 AMEX Cardholder name and address match
        /// </summary>
        AMEX_NameAddress_Match = 51,

        /// <summary>
        /// 4 AMEX Cardholder name  match
        /// </summary>
        AMEX_Name_Match = 52,

        /// <summary>
        /// 5 AMEX Cardholder nameincorrect ZIP match
        /// </summary>
        AMEX_NameIncorrect_ZIP_Match = 53,

        /// <summary>
        /// 6 AMEX Cardholder nameincorrect, Address and ZIP match
        /// </summary>
        AMEX_NameIncorrect_AddressZIP_Match = 54,

        /// <summary>
        /// 7 AMEX Cardholder nameincorrect, Address and ZIP match
        /// </summary>
        AMEX_NameIncorrect_Address_Match = 55,

        /// <summary>
        /// 8 Cardholder, all do not match
        /// </summary>
        AMEX_NoMatch = 56,
    }

    public enum CVV2ResponseCode
    {
        /// <summary>
        /// M CVV2/CVC2/CID - Match
        /// </summary>
        CVV2Match = 77,

        /// <summary>
        /// N CVV2/CVC2/CID - No Match
        /// </summary>
        CVV2NoMatch = 78,

        /// <summary>
        /// P Not Processed
        /// </summary>
        NotProcessed = 80,

        /// <summary>
        /// S Merchant has indicated that Verification Code is not present on card
        /// </summary>
        CVV2NotPresentOnCard = 83,

        /// <summary>
        /// U Issuer is not certified and/or has not provided Visa encryption keys
        /// </summary>
        IssuerNotCertified = 85,
    }

 

    /// <summary>
    /// CardType values for transctions
    /// </summary>
    public enum CardType
    {
        Unknown = 0,
        CT_302_Discover_06_16 = 302,
        CT_305_MasterCard_05_16 = 305,
        CT_305_MasterCard_36_16 = 3051,
        CT_306_VISA_04_16 = 306,
        CT_307_AMEX_03_15 = 307,
        CT_309_JCB_03_16 = 309,
        CT_310_Diners_03_14 = 310,
        CT_315_MasterCard_07_16 = 315
    }


}
