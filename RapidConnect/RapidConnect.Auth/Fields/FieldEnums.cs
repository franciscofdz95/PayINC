using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Paysafe.RapidConnect.Auth
{

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("PymtType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum PymtTypeType
    {

        /// <remarks/>
        AltCNP,

        /// <remarks/>
        Check,

        /// <remarks/>
        Credit,

        /// <remarks/>
        Debit,

        /// <remarks/>
        EBT,

        /// <remarks/>
        Fleet,

        /// <remarks/>
        PLDebit,

        /// <remarks/>
        Prepaid,

        /// <remarks/>
        PvtLabl,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ReversalInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ReversalIndType
    {

        /// <remarks/>
        Timeout,

        /// <remarks/>
        Void,

        /// <remarks/>
        VoidFr,

        /// <remarks/>
        TORVoid,

        /// <remarks/>
        Partial,

        /// <remarks/>
        EditErr,

        /// <remarks/>
        MACVeri,

        /// <remarks/>
        MACSync,

        /// <remarks/>
        EncrErr,

        /// <remarks/>
        SystErr,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("TxnType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum TxnTypeType
    {

        /// <remarks/>
        Activation,

        /// <remarks/>
        Authorization,

        /// <remarks/>
        BalanceInquiry,

        /// <remarks/>
        BalanceLock,

        /// <remarks/>
        BatchSettleDetail,

        /// <remarks/>
        BatchSettleL3,

        /// <remarks/>
        CanadaKeyRequest,

        /// <remarks/>
        CashAdvance,

        /// <remarks/>
        Cashout,

        /// <remarks/>
        CashoutActiveStatus,

        /// <remarks/>
        Change,

        /// <remarks/>
        CloseBatch,

        /// <remarks/>
        Completion,

        /// <remarks/>
        Custom,

        /// <remarks/>
        DisableInternetUse,

        /// <remarks/>
        EchoTest,

        /// <remarks/>
        FileDownload,

        /// <remarks/>
        FraudScore,

        /// <remarks/>
        GenerateKey,

        /// <remarks/>
        History,

        /// <remarks/>
        HostTotals,

        /// <remarks/>
        InternetActivation,

        /// <remarks/>
        Load,

        /// <remarks/>
        OpenBatch,

        /// <remarks/>
        PCL3AddDetail,

        /// <remarks/>
        Redemption,

        /// <remarks/>
        RedemptionUnlock,

        /// <remarks/>
        Refund,

        /// <remarks/>
        Reload,

        /// <remarks/>
        Sale,

        /// <remarks/>
        TACertAuthority,

        /// <remarks/>
        TAKeyRequest,

        /// <remarks/>
        TATokenRequest,

        /// <remarks/>
        Verification,

        /// <remarks/>
        VoucherClear,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("POSCondCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum POSCondCodeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("00")]
        Item00,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("01")]
        Item01,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("02")]
        Item02,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("03")]
        Item03,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("04")]
        Item04,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("05")]
        Item05,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("06")]
        Item06,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("08")]
        Item08,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("59")]
        Item59,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("71")]
        Item71,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("TermCatCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum TermCatCodeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("00")]
        Item00,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("01")]
        Item01,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("05")]
        Item05,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("06")]
        Item06,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("07")]
        Item07,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("08")]
        Item08,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("09")]
        Item09,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("12")]
        Item12,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("13")]
        Item13,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("17")]
        Item17,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("18")]
        Item18,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("TermEntryCapablt", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum TermEntryCapabltType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("00")]
        Item00,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("01")]
        Item01,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("02")]
        Item02,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("03")]
        Item03,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("04")]
        Item04,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("05")]
        Item05,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("06")]
        Item06,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("07")]
        Item07,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("08")]
        Item08,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("09")]
        Item09,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("10")]
        Item10,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("11")]
        Item11,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("12")]
        Item12,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("TermLocInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum TermLocIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CardCaptCap", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CardCaptCapType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ProgramID", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ProgramIDType
    {

        /// <remarks/>
        InComm,

        /// <remarks/>
        Solspark,

        /// <remarks/>
        Blackhawk,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("SettleInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SettleIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("PLPOSDebitFlg", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum PLPOSDebitFlgType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        C,

        /// <remarks/>
        D,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("NetAccInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum NetAccIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        C,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("NonUSMerch", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum NonUSMerchType
    {

        /// <remarks/>
        Canadian,

        /// <remarks/>
        Mexican,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("DigWltInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum DigWltIndType
    {

        /// <remarks/>
        Staged,

        /// <remarks/>
        Passthru,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("DigWltProgType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum DigWltProgTypeType
    {

        /// <remarks/>
        AndroidPay,

        /// <remarks/>
        ApplePay,

        /// <remarks/>
        MerchToken,

        /// <remarks/>
        PayButton,

        /// <remarks/>
        SamsungPay,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("TranInit", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum TranInitType
    {

        /// <remarks/>
        Merchant,

        /// <remarks/>
        Terminal,

        /// <remarks/>
        Customer,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("PymntSvc", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum PymntSvcType
    {

        /// <remarks/>
        Incrmnt,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("BillPymtTxnInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum BillPymtTxnIndType
    {

        /// <remarks/>
        Single,

        /// <remarks/>
        Recurring,

        /// <remarks/>
        Installment,

        /// <remarks/>
        Deferred,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("PFInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum PFIndType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CardType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CardTypeType
    {

        /// <remarks/>
        Amex,

        /// <remarks/>
        Diners,

        /// <remarks/>
        Discover,

        /// <remarks/>
        JCB,

        /// <remarks/>
        MaestroInt,

        /// <remarks/>
        MasterCard,

        /// <remarks/>
        Visa,

        /// <remarks/>
        GiftCard,

        /// <remarks/>
        PPayCL,

        /// <remarks/>
        CarCareOne,

        /// <remarks/>
        CostPlus,

        /// <remarks/>
        Dicks,

        /// <remarks/>
        Exxon,

        /// <remarks/>
        GenProp,

        /// <remarks/>
        Gulf,

        /// <remarks/>
        Shell,

        /// <remarks/>
        Sinclair,

        /// <remarks/>
        SpeedPass,

        /// <remarks/>
        Sunoco,

        /// <remarks/>
        ValeroUCC,

        /// <remarks/>
        Mexican,

        /// <remarks/>
        BPBusiness,

        /// <remarks/>
        Buypass,

        /// <remarks/>
        EssoFleet,

        /// <remarks/>
        ExxonFleet,

        /// <remarks/>
        FleetCor,

        /// <remarks/>
        FleetOne,

        /// <remarks/>
        MCFleet,

        /// <remarks/>
        ValeroFlt,

        /// <remarks/>
        VisaFleet,

        /// <remarks/>
        Voyager,

        /// <remarks/>
        Wex,

        /// <remarks/>
        Paypal,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("AVSResultCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum AVSResultCodeType
    {

        /// <remarks/>
        A,

        /// <remarks/>
        B,

        /// <remarks/>
        C,

        /// <remarks/>
        D,

        /// <remarks/>
        E,

        /// <remarks/>
        F,

        /// <remarks/>
        G,

        /// <remarks/>
        I,

        /// <remarks/>
        K,

        /// <remarks/>
        L,

        /// <remarks/>
        M,

        /// <remarks/>
        N,

        /// <remarks/>
        O,

        /// <remarks/>
        P,

        /// <remarks/>
        R,

        /// <remarks/>
        S,

        /// <remarks/>
        T,

        /// <remarks/>
        U,

        /// <remarks/>
        W,

        /// <remarks/>
        X,

        /// <remarks/>
        Y,

        /// <remarks/>
        Z,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CCVInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CCVIndType
    {

        /// <remarks/>
        Ntprvd,

        /// <remarks/>
        Prvded,

        /// <remarks/>
        Illegible,

        /// <remarks/>
        NtOnCrd,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CCVResultCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CCVResultCodeType
    {

        /// <remarks/>
        Match,

        /// <remarks/>
        NoMtch,

        /// <remarks/>
        NotPrc,

        /// <remarks/>
        NotPrv,

        /// <remarks/>
        NotPrt,

        /// <remarks/>
        Unknwn,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("InfoReqInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum InfoReqIndType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CHIDMethod", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CHIDMethodType
    {

        /// <remarks/>
        MOTO,

        /// <remarks/>
        PIN,

        /// <remarks/>
        QuickServ,

        /// <remarks/>
        Signature,

        /// <remarks/>
        Unknwn,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("DfrdPymtPlan", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum DfrdPymtPlanType
    {

        /// <remarks/>
        NoInterest,

        /// <remarks/>
        Interest,

        /// <remarks/>
        PayLater,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ChkSvcPvdr", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ChkSvcPvdrType
    {

        /// <remarks/>
        TeleCheck,

        /// <remarks/>
        TeleCheckECA,

        /// <remarks/>
        TeleCheckICA,

        /// <remarks/>
        TeleCheckCBP,

        /// <remarks/>
        TeleCheckPPD,

        /// <remarks/>
        Certegy,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ChkEntryMethod", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ChkEntryMethodType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ChkType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ChkTypeType
    {

        /// <remarks/>
        P,

        /// <remarks/>
        C,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ECAStatus", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ECAStatusType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("NFTFChkType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum NFTFChkTypeType
    {

        /// <remarks/>
        P,

        /// <remarks/>
        C,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("NFTFRelType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum NFTFRelTypeType
    {

        /// <remarks/>
        D,

        /// <remarks/>
        P,

        /// <remarks/>
        S,

        /// <remarks/>
        X,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("NFTFPrimIDType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum NFTFPrimIDTypeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("NFTFSecIDType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum NFTFSecIDTypeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("NFTFVIPInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum NFTFVIPIndType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("NFTFACHStat", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum NFTFACHStatType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("NFTFPreFlag", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum NFTFPreFlagType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("AddAmtType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum AddAmtTypeType
    {

        /// <remarks/>
        Cashback,

        /// <remarks/>
        Surchrg,

        /// <remarks/>
        Hltcare,

        /// <remarks/>
        Transit,

        /// <remarks/>
        RX,

        /// <remarks/>
        Vision,

        /// <remarks/>
        Clinical,

        /// <remarks/>
        Dental,

        /// <remarks/>
        Copay,

        /// <remarks/>
        FirstAuthAmt,

        /// <remarks/>
        PreAuthAmt,

        /// <remarks/>
        TotalAuthAmt,

        /// <remarks/>
        Tax,

        /// <remarks/>
        Fee,

        /// <remarks/>
        BegBal,

        /// <remarks/>
        EndingBal,

        /// <remarks/>
        AvailBal,

        /// <remarks/>
        LedgerBal,

        /// <remarks/>
        HoldBal,

        /// <remarks/>
        OrigReqAmt,

        /// <remarks/>
        OpenToBuy,

        /// <remarks/>
        Fuel,

        /// <remarks/>
        Service,

        /// <remarks/>
        eWICDiscount,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("PartAuthrztnApprvlCapablt", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum PartAuthrztnApprvlCapabltType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("FinAmtInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum FinAmtIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("SctyLvl", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SctyLvlType
    {

        /// <remarks/>
        Tknizatn,

        /// <remarks/>
        EncrptTknizatn,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("EncrptType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum EncrptTypeType
    {

        /// <remarks/>
        RSA,

        /// <remarks/>
        Verifone,

        /// <remarks/>
        VSP,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3DES")]
        Item3DES,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("EncrptTrgt", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum EncrptTrgtType
    {

        /// <remarks/>
        Track1,

        /// <remarks/>
        Track2,

        /// <remarks/>
        BothTracks,

        /// <remarks/>
        PAN,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("DeviceType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum DeviceTypeType
    {

        /// <remarks/>
        INGENICO,

        /// <remarks/>
        VERIFONE,

        /// <remarks/>
        MAGTEK,

        /// <remarks/>
        IDTECH,

        /// <remarks/>
        EQUINOX,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("PropTknFlg", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum PropTknFlgType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("EcommTxnInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum EcommTxnIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("01")]
        Item01,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("02")]
        Item02,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("03")]
        Item03,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("04")]
        Item04,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("05")]
        Item05,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("06")]
        Item06,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("07")]
        Item07,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CAVVResultCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CAVVResultCodeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("6")]
        Item6,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("7")]
        Item7,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("8")]
        Item8,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("9")]
        Item9,

        /// <remarks/>
        A,

        /// <remarks/>
        B,

        /// <remarks/>
        C,

        /// <remarks/>
        D,

        /// <remarks/>
        E,

        /// <remarks/>
        I,

        /// <remarks/>
        U,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("Safekey", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SafekeyType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("6")]
        Item6,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("7")]
        Item7,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("8")]
        Item8,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("9")]
        Item9,

        /// <remarks/>
        A,

        /// <remarks/>
        B,

        /// <remarks/>
        C,

        /// <remarks/>
        D,

        /// <remarks/>
        I,

        /// <remarks/>
        U,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("UCAFCollectInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum UCAFCollectIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("6")]
        Item6,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("7")]
        Item7,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("8")]
        Item8,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("DiscAuthType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum DiscAuthTypeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("SecDataDowngrade", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SecDataDowngradeType
    {

        /// <remarks/>
        SecDataMissing,

        /// <remarks/>
        SecDataInvalid,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ACI", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ACIType
    {

        /// <remarks/>
        P,

        /// <remarks/>
        I,

        /// <remarks/>
        Y,

        /// <remarks/>
        R,

        /// <remarks/>
        A,

        /// <remarks/>
        B,

        /// <remarks/>
        C,

        /// <remarks/>
        E,

        /// <remarks/>
        F,

        /// <remarks/>
        J,

        /// <remarks/>
        K,

        /// <remarks/>
        N,

        /// <remarks/>
        S,

        /// <remarks/>
        T,

        /// <remarks/>
        U,

        /// <remarks/>
        V,

        /// <remarks/>
        W,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("MrktSpecificDataInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum MrktSpecificDataIndType
    {

        /// <remarks/>
        BillPayment,

        /// <remarks/>
        Healthcare,

        /// <remarks/>
        Transit,

        /// <remarks/>
        EcomAgg,

        /// <remarks/>
        B2B,

        /// <remarks/>
        Hotel,

        /// <remarks/>
        AutoRental,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ExistingDebtInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ExistingDebtIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("TaxAmtCapablt", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum TaxAmtCapabltType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        VB,

        /// <remarks/>
        VC,

        /// <remarks/>
        VP,

        /// <remarks/>
        TX,

        /// <remarks/>
        NA,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CheckoutInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CheckoutIndType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("QCI", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum QCIType
    {

        /// <remarks/>
        Y,

        /// <remarks/>
        N,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("VisaAuthInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum VisaAuthIndType
    {

        /// <remarks/>
        ReAuth,

        /// <remarks/>
        ReSubmit,

        /// <remarks/>
        EstAuth,

        /// <remarks/>
        CrdOnFile,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("StoredCredInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum StoredCredIndType
    {

        /// <remarks/>
        Initial,

        /// <remarks/>
        Subsequent,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CofSchedInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CofSchedIndType
    {

        /// <remarks/>
        Scheduled,

        /// <remarks/>
        Unscheduled,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("MCMSDI", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum MCMSDIType
    {

        /// <remarks/>
        BillPayment,

        /// <remarks/>
        Healthcare,

        /// <remarks/>
        Transit,

        /// <remarks/>
        EcomAgg,

        /// <remarks/>
        B2B,

        /// <remarks/>
        Hotel,

        /// <remarks/>
        AutoRental,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CCVErrorCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CCVErrorCodeType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("POSEntryModeChg", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum POSEntryModeChgType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("MCACI", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum MCACIType
    {

        /// <remarks/>
        P,

        /// <remarks/>
        I,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("FinAuthInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum FinAuthIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("TranIntgClass", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum TranIntgClassType
    {

        /// <remarks/>
        Checkout,

        /// <remarks/>
        Digital,

        /// <remarks/>
        EMV,

        /// <remarks/>
        Enhanced,

        /// <remarks/>
        Generic,

        /// <remarks/>
        Keyed,

        /// <remarks/>
        Swiped,

        /// <remarks/>
        Token,

        /// <remarks/>
        Unknown,

        /// <remarks/>
        UnknownCNP,

        /// <remarks/>
        Validated,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("MOTOInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum MOTOIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("RegUserInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum RegUserIndType
    {

        /// <remarks/>
        Y,

        /// <remarks/>
        N,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("DiscAuthInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum DiscAuthIndType
    {

        /// <remarks/>
        ReAuth,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("PartShipInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum PartShipIndType
    {

        /// <remarks/>
        Partial,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("GdSoldCd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum GdSoldCdType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1000")]
        Item1000,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ReAuthInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ReAuthIndType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("EBTType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum EBTTypeType
    {

        /// <remarks/>
        EBTCash,

        /// <remarks/>
        SNAP,

        /// <remarks/>
        eWIC,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("UPCPLUInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum UPCPLUIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CanDebitTransCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CanDebitTransCodeType
    {

        /// <remarks/>
        KeyRequest,

        /// <remarks/>
        Saving,

        /// <remarks/>
        Checking,

        /// <remarks/>
        RefundSaving,

        /// <remarks/>
        RefundChecking,

        /// <remarks/>
        AdjRefundSaving,

        /// <remarks/>
        AdjRefundChecking,

        /// <remarks/>
        AdjSaving,

        /// <remarks/>
        AdjChecking,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("TaxInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum TaxIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ComCardType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ComCardTypeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("01")]
        Item01,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("02")]
        Item02,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("03")]
        Item03,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("04")]
        Item04,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("L3ItemQtyExp", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum L3ItemQtyExpType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("L3TaxInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum L3TaxIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("L3TaxRtExp", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum L3TaxRtExpType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("L3DbCrInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum L3DbCrIndType
    {

        /// <remarks/>
        D,

        /// <remarks/>
        C,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("L3LineItmDtlInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum L3LineItmDtlIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("L3TaxTypeId", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum L3TaxTypeIdType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("00")]
        Item00,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("01")]
        Item01,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("02")]
        Item02,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("03")]
        Item03,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("04")]
        Item04,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("05")]
        Item05,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("06")]
        Item06,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("07")]
        Item07,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("08")]
        Item08,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("09")]
        Item09,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("10")]
        Item10,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("11")]
        Item11,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("12")]
        Item12,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("13")]
        Item13,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CHFullNmRes", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CHFullNmResType
    {

        /// <remarks/>
        M,

        /// <remarks/>
        F,

        /// <remarks/>
        L,

        /// <remarks/>
        N,

        /// <remarks/>
        W,

        /// <remarks/>
        U,

        /// <remarks/>
        P,

        /// <remarks/>
        K,

        /// <remarks/>
        B,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CustTelType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CustTelTypeType
    {

        /// <remarks/>
        D,

        /// <remarks/>
        H,

        /// <remarks/>
        N,

        /// <remarks/>
        W,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ShipToTelType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ShipToTelTypeType
    {

        /// <remarks/>
        D,

        /// <remarks/>
        H,

        /// <remarks/>
        N,

        /// <remarks/>
        W,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("DelivType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum DelivTypeType
    {

        /// <remarks/>
        CNC,

        /// <remarks/>
        DIG,

        /// <remarks/>
        PHY,

        /// <remarks/>
        SVC,

        /// <remarks/>
        TBD,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ShippingCarrier", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ShippingCarrierType
    {

        /// <remarks/>
        DHL,

        /// <remarks/>
        FedEx,

        /// <remarks/>
        Greyhound,

        /// <remarks/>
        Other,

        /// <remarks/>
        Purolator,

        /// <remarks/>
        USPS,

        /// <remarks/>
        UPS,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ShippingMthd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ShippingMthdType
    {

        /// <remarks/>
        C,

        /// <remarks/>
        D,

        /// <remarks/>
        E,

        /// <remarks/>
        G,

        /// <remarks/>
        I,

        /// <remarks/>
        M,

        /// <remarks/>
        N,

        /// <remarks/>
        O,

        /// <remarks/>
        P,

        /// <remarks/>
        S,

        /// <remarks/>
        T,

        /// <remarks/>
        W,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("EschtblTxn", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum EschtblTxnType
    {

        /// <remarks/>
        No,

        /// <remarks/>
        Yes,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("SVActType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SVActTypeType
    {

        /// <remarks/>
        C,

        /// <remarks/>
        F,

        /// <remarks/>
        P,

        /// <remarks/>
        S,

        /// <remarks/>
        V,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("SAACI", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SAACIType
    {

        /// <remarks/>
        I,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("SAMrktSpecificDataInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SAMrktSpecificDataIndType
    {

        /// <remarks/>
        B,

        /// <remarks/>
        G,

        /// <remarks/>
        H,

        /// <remarks/>
        Q,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("DCCInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum DCCIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("TotReqDate", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum TotReqDateType
    {

        /// <remarks/>
        ShiftRPT,

        /// <remarks/>
        CloseBatch,

        /// <remarks/>
        CurDayRPT,

        /// <remarks/>
        PrevDayRPT,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3rdDayRPT")]
        Item3rdDayRPT,

        /// <remarks/>
        CloseShift,

        /// <remarks/>
        SiteCurDay,

        /// <remarks/>
        SitePrvDay,

        /// <remarks/>
        Site3rdDay,

        /// <remarks/>
        SettleDate,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CardTag", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CardTagType
    {

        /// <remarks/>
        CC,

        /// <remarks/>
        TE,

        /// <remarks/>
        DS,

        /// <remarks/>
        AO,

        /// <remarks/>
        DB,

        /// <remarks/>
        FL,

        /// <remarks/>
        CS,

        /// <remarks/>
        PR,

        /// <remarks/>
        CK,

        /// <remarks/>
        EF,

        /// <remarks/>
        EC,

        /// <remarks/>
        SV1,

        /// <remarks/>
        SV2,

        /// <remarks/>
        SV3,

        /// <remarks/>
        SV4,

        /// <remarks/>
        ECA,

        /// <remarks/>
        WIC,

        /// <remarks/>
        EK,

        /// <remarks/>
        MC,

        /// <remarks/>
        VS,

        /// <remarks/>
        AMX,

        /// <remarks/>
        DIS,

        /// <remarks/>
        DBC,

        /// <remarks/>
        PPD,

        /// <remarks/>
        PP1,

        /// <remarks/>
        PP3,

        /// <remarks/>
        PP4,

        /// <remarks/>
        SP,

        /// <remarks/>
        HD,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ServLvl", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ServLvlType
    {

        /// <remarks/>
        F,

        /// <remarks/>
        S,

        /// <remarks/>
        N,

        /// <remarks/>
        X,

        /// <remarks/>
        O,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("6")]
        Item6,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("7")]
        Item7,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("8")]
        Item8,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("9")]
        Item9,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("NumOfProds", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum NumOfProdsType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("01")]
        Item01,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("02")]
        Item02,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("03")]
        Item03,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("04")]
        Item04,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("05")]
        Item05,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("06")]
        Item06,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("07")]
        Item07,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("08")]
        Item08,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("09")]
        Item09,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("10")]
        Item10,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("UnitOfMsure", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum UnitOfMsureType
    {

        /// <remarks/>
        C,

        /// <remarks/>
        G,

        /// <remarks/>
        K,

        /// <remarks/>
        L,

        /// <remarks/>
        P,

        /// <remarks/>
        Q,

        /// <remarks/>
        U,

        /// <remarks/>
        Z,

        /// <remarks/>
        O,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("6")]
        Item6,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("7")]
        Item7,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("8")]
        Item8,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("9")]
        Item9,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("FileType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum FileTypeType
    {

        /// <remarks/>
        EMV2KEY,

        /// <remarks/>
        MAIL,

        /// <remarks/>
        CARDTABLE,

        /// <remarks/>
        DYNCRDTBL,

        /// <remarks/>
        SITECFG,

        /// <remarks/>
        FUELRPT,

        /// <remarks/>
        HOSTDISC,

        /// <remarks/>
        RECTXT,

        /// <remarks/>
        TABLE,

        /// <remarks/>
        TERMAIL,

        /// <remarks/>
        MEXLOCBIN,

        /// <remarks/>
        MEXPVLBIN,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("SubFileType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SubFileTypeType
    {

        /// <remarks/>
        BIN,

        /// <remarks/>
        RULES,

        /// <remarks/>
        RESTRCTION,

        /// <remarks/>
        SAF,

        /// <remarks/>
        PROMPT,

        /// <remarks/>
        PRODUCT,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("FunCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum FunCodeType
    {

        /// <remarks/>
        R,

        /// <remarks/>
        D,

        /// <remarks/>
        F,

        /// <remarks/>
        U,

        /// <remarks/>
        N,

        /// <remarks/>
        C,

        /// <remarks/>
        L,

        /// <remarks/>
        E,

        /// <remarks/>
        M,

        /// <remarks/>
        P,

        /// <remarks/>
        X,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("ProgramInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum ProgramIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("6")]
        Item6,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("HotelNoShow", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum HotelNoShowType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("LodChargeType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum LodChargeTypeType
    {

        /// <remarks/>
        Lodging,

        /// <remarks/>
        Restaurant,

        /// <remarks/>
        GiftShop,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("AutoNoShow", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum AutoNoShowType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("RentalTaxInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum RentalTaxIndType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("DelChrgInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum DelChrgIndType
    {

        /// <remarks/>
        DelChrg,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("SettleTxnType", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SettleTxnTypeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("6")]
        Item6,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("7")]
        Item7,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("8")]
        Item8,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("9")]
        Item9,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("10")]
        Item10,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("11")]
        Item11,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("12")]
        Item12,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("13")]
        Item13,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("14")]
        Item14,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("RPS", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum RPSType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("0")]
        Item0,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("6")]
        Item6,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("7")]
        Item7,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("8")]
        Item8,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("9")]
        Item9,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("PrintInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum PrintIndType
    {

        /// <remarks/>
        Y,

        /// <remarks/>
        N,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("CustMatInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum CustMatIndType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("AddChgInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum AddChgIndType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("FrdScoreInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum FrdScoreIndType
    {

        /// <remarks/>
        Y,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("MembInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum MembIndType
    {

        /// <remarks/>
        M,

        /// <remarks/>
        G,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("MTProcessInd", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum MTProcessIndType
    {

        /// <remarks/>
        Funding,

        /// <remarks/>
        Payment,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("PmntTypeId", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum PmntTypeIdType
    {

        /// <remarks/>
        P2P,

        /// <remarks/>
        P2PBankInit,

        /// <remarks/>
        MerchDisb,

        /// <remarks/>
        GovDisb,

        /// <remarks/>
        FundsDisb,

        /// <remarks/>
        OLGambling,

        /// <remarks/>
        WltTrnsfr,

        /// <remarks/>
        LoyaltyOfrs,

        /// <remarks/>
        GamblingPay,

        /// <remarks/>
        B2B,

        /// <remarks/>
        PayrollDisb,

        /// <remarks/>
        MerchInitMT,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("FndSrc", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum FndSrcType
    {

        /// <remarks/>
        Credit,

        /// <remarks/>
        Debit,

        /// <remarks/>
        Prepaid,

        /// <remarks/>
        DepAcct,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("RecvStateCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum RecvStateCodeType
    {

        /// <remarks/>
        AL,

        /// <remarks/>
        AK,

        /// <remarks/>
        AZ,

        /// <remarks/>
        AR,

        /// <remarks/>
        CA,

        /// <remarks/>
        CO,

        /// <remarks/>
        CT,

        /// <remarks/>
        DE,

        /// <remarks/>
        DC,

        /// <remarks/>
        FL,

        /// <remarks/>
        GA,

        /// <remarks/>
        HI,

        /// <remarks/>
        ID,

        /// <remarks/>
        IL,

        /// <remarks/>
        IN,

        /// <remarks/>
        IA,

        /// <remarks/>
        KS,

        /// <remarks/>
        KY,

        /// <remarks/>
        LA,

        /// <remarks/>
        ME,

        /// <remarks/>
        MD,

        /// <remarks/>
        MA,

        /// <remarks/>
        MI,

        /// <remarks/>
        MN,

        /// <remarks/>
        MS,

        /// <remarks/>
        MO,

        /// <remarks/>
        MT,

        /// <remarks/>
        NE,

        /// <remarks/>
        NV,

        /// <remarks/>
        NH,

        /// <remarks/>
        NJ,

        /// <remarks/>
        NM,

        /// <remarks/>
        NY,

        /// <remarks/>
        NC,

        /// <remarks/>
        ND,

        /// <remarks/>
        OH,

        /// <remarks/>
        OK,

        /// <remarks/>
        OR,

        /// <remarks/>
        PA,

        /// <remarks/>
        MY,

        /// <remarks/>
        RI,

        /// <remarks/>
        SC,

        /// <remarks/>
        SD,

        /// <remarks/>
        TN,

        /// <remarks/>
        TX,

        /// <remarks/>
        UT,

        /// <remarks/>
        VT,

        /// <remarks/>
        VA,

        /// <remarks/>
        WA,

        /// <remarks/>
        WV,

        /// <remarks/>
        WI,

        /// <remarks/>
        WY,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("RecvCtryCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum RecvCtryCodeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("840")]
        Item840,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("SendStateCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SendStateCodeType
    {

        /// <remarks/>
        AL,

        /// <remarks/>
        AK,

        /// <remarks/>
        AZ,

        /// <remarks/>
        AR,

        /// <remarks/>
        CA,

        /// <remarks/>
        CO,

        /// <remarks/>
        CT,

        /// <remarks/>
        DE,

        /// <remarks/>
        DC,

        /// <remarks/>
        FL,

        /// <remarks/>
        GA,

        /// <remarks/>
        HI,

        /// <remarks/>
        ID,

        /// <remarks/>
        IL,

        /// <remarks/>
        IN,

        /// <remarks/>
        IA,

        /// <remarks/>
        KS,

        /// <remarks/>
        KY,

        /// <remarks/>
        LA,

        /// <remarks/>
        ME,

        /// <remarks/>
        MD,

        /// <remarks/>
        MA,

        /// <remarks/>
        MI,

        /// <remarks/>
        MN,

        /// <remarks/>
        MS,

        /// <remarks/>
        MO,

        /// <remarks/>
        MT,

        /// <remarks/>
        NE,

        /// <remarks/>
        NV,

        /// <remarks/>
        NH,

        /// <remarks/>
        NJ,

        /// <remarks/>
        NM,

        /// <remarks/>
        NY,

        /// <remarks/>
        NC,

        /// <remarks/>
        ND,

        /// <remarks/>
        OH,

        /// <remarks/>
        OK,

        /// <remarks/>
        OR,

        /// <remarks/>
        PA,

        /// <remarks/>
        MY,

        /// <remarks/>
        RI,

        /// <remarks/>
        SC,

        /// <remarks/>
        SD,

        /// <remarks/>
        TN,

        /// <remarks/>
        TX,

        /// <remarks/>
        UT,

        /// <remarks/>
        VT,

        /// <remarks/>
        VA,

        /// <remarks/>
        WA,

        /// <remarks/>
        WV,

        /// <remarks/>
        WI,

        /// <remarks/>
        WY,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("SendCtryCode", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public enum SendCtryCodeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("840")]
        Item840,
    }
}
