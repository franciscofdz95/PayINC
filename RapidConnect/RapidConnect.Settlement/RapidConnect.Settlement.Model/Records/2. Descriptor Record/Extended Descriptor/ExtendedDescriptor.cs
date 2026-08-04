using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.Rapidconnect.Settlement.Model
{
    /// <summary>
    /// Extended Descriptor "XN01"
    /// </summary>
    public class ExtendedDescriptor : IBaseRecord
    {
        #region Members
        /// <summary>
        /// Constant "XN01"
        /// Size 4
        /// </summary>        
        private string _recordID = "XN01";
        public string RecordID { get { return _recordID; } set { _recordID = value; } }

        /// <summary>
        /// Sequence Number
        /// Size 6
        /// </summary>
        private string _sequenceNo = string.Empty;
        public string SequenceNo { get { return _sequenceNo; } set { _sequenceNo = value; } }
   
        /// <summary>
        /// MarketSpecificData Left-Justified, trailing spaces
        /// Size 25
        /// </summary>
        private string _marketSpecificData = string.Empty;
        public virtual string MarketSpecificData { get { return _marketSpecificData; } set { _marketSpecificData = value; } }
       

        /// <summary>
        /// Space Filled
        /// Size 45
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }
        #endregion
    }

    /// <summary>
    /// Direct Marketing/ E-Commerce Market Specific Data    
    /// </summary>
    public class Mkt_ECommerce //: ExtendedDescriptor
    {
        #region Members        
        /// <summary>
        /// Order Number
        /// Size 15
        /// Left justified, trailing spaces
        /// </summary>
        private string _orderNo = string.Empty;
        public string OrderNo { get { return _orderNo; } set { _orderNo = value; } }


        /// <summary>
        /// CustomerServiceNo        
        /// Size 10
        /// Strictly numeric includes areacode , exchange and number. (no hyphens)
        /// </summary>
        private string _customerServiceNo = string.Empty;
        public string CustomerServiceNo { get { return _customerServiceNo; } set { _customerServiceNo = value; } }
        
        #endregion
    }

    /// <summary>
    /// Lodging ( Visa - STAR)    
    /// </summary>
    public class Mkt_Lodging //: ExtendedDescriptor
    {
        #region Members
        /// <summary>
        /// Folio Number
        /// Size 25
        /// Left justified, trailing spaces
        /// </summary>
        private string _folioNo = string.Empty;
        public string FolioNo { get { return _folioNo; } set { _folioNo = value; } }

        #endregion
    }

    /// <summary>
    /// Car Rental ( Visa - STAR)    
    /// </summary>
    public class Mkt_CarRental //: ExtendedDescriptor
    {
        #region Members
        /// <summary>
        /// Car Rental Agreement Number
        /// Size 25
        /// Left justified, trailing spaces
        /// </summary>
        private string _carRentalAgreementNo = string.Empty;
        public string CarRentalAgreementNo { get { return _carRentalAgreementNo; } set { _carRentalAgreementNo = value; } }

        #endregion
    }

    /// <summary>
    /// Cruise Line AMEX only    
    /// </summary>
    public class Mkt_CruiseLine //: ExtendedDescriptor
    {
        #region Members
        /// <summary>
        /// AMEX Extended Payment Code
        /// Size 2
        /// "00" Extended Payment Not Requested 
        /// "12" Extended Payment Requested
        /// </summary>
        private string _extendedPaymentCode = string.Empty;
        public string ExtendedPaymentCode { get { return _extendedPaymentCode; } set { _extendedPaymentCode = value; } }

        /// <summary>
        /// AMEX Ticket Number
        /// Size 14
        /// </summary>
        private string _ticketNo = string.Empty;
        public string TicketNo { get { return _ticketNo; } set { _ticketNo = value; } }

        /// <summary>
        /// Space Filled
        /// Size 9
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }
        #endregion
    }

    /// <summary>
    /// Visa Fleet Card at Fuel Location   
    /// </summary>
    public class Mkt_VisaFleetCard //: ExtendedDescriptor
    {
        #region Members
        /// <summary>
        /// Customer Code
        /// Size 17
        /// Left justified, trailing spaces
        /// </summary>
        private string _customerCode = string.Empty;
        public string CustomerCode { get { return _customerCode; } set { _customerCode = value; } }


        /// <summary>
        /// Space Filled
        /// Size 8
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }

        #endregion
    }

    /// <summary>
    /// Visa Purchase Card at Fuel Location   
    /// </summary>
    public class Mkt_VisaPurchaseCard //: ExtendedDescriptor
    {
        #region Members
        /// <summary>
        /// Customer Code
        /// Size 17
        /// Left justified, trailing spaces
        /// </summary>
        private string _customerCode = string.Empty;
        public string CustomerCode { get { return _customerCode; } set { _customerCode = value; } }


        /// <summary>
        /// Space Filled
        /// Size 8
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }

        #endregion
    }

    /// <summary>
    /// MasterCard Purchase Card at Fuel Location   
    /// </summary>
    public class Mkt_MasterCardPurchaseCard //: ExtendedDescriptor
    {
        #region Members
        /// <summary>
        /// Customer Code
        /// Size 25
        /// Left justified, trailing spaces
        /// </summary>
        private string _customerCode = string.Empty;
        public string CustomerCode { get { return _customerCode; } set { _customerCode = value; } }

        #endregion
    }

    /// <summary>
    /// AMEX Purchase Card at Fuel Location   
    /// </summary>
    public class Mkt_AMEXCardPurchaseCard //: ExtendedDescriptor
    {
        #region Members
        /// <summary>
        /// Customer Code
        /// Size 25
        /// Left justified, trailing spaces
        /// Limited to first 17 positions of field 
        /// </summary>
        private string _customerCode = string.Empty;
        public string CustomerCode { get { return _customerCode; } set { _customerCode = value; } }

        #endregion
    }

    /// <summary>
    /// STAR Fleet Purchase Card at Fuel Location   
    /// </summary>
    public class Mkt_STARFleet //: ExtendedDescriptor
    {
        #region Members
        /// <summary>
        /// Customer Code
        /// Size 17
        /// Left justified, trailing spaces        
        /// </summary>
        private string _customerCode = string.Empty;
        public string CustomerCode { get { return _customerCode; } set { _customerCode = value; } }


        /// <summary>
        /// Space Filled
        /// Size 8
        /// </summary>
        private string _filler = string.Empty;
        public string Filler { get { return _filler; } set { _filler = value; } }

        #endregion
    }
}

