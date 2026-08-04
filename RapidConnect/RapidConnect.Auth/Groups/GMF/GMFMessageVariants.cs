using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Paysafe.RapidConnect.Auth
{
    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.0.30319.1")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "com/firstdata/Merchant/gmfV7.06")]
    [System.Xml.Serialization.XmlRootAttribute("GMF", Namespace = "com/firstdata/Merchant/gmfV7.06", IsNullable = false)]
    public partial class GMFMessageVariants
    {

        private object itemField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("AdminRequest", typeof(AdminRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("AdminResponse", typeof(AdminResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("AltCNPRequest", typeof(AltCNPRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("AltCNPResponse", typeof(AltCNPResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("BatchRequest", typeof(BatchRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("BatchResponse", typeof(BatchResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("CheckRequest", typeof(CheckRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("CheckResponse", typeof(CheckResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("CreditRequest", typeof(CreditRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("CreditResponse", typeof(CreditResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("DebitRequest", typeof(DebitRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("DebitResponse", typeof(DebitResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("EBTRequest", typeof(EBTRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("EBTResponse", typeof(EBTResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("FleetRequest", typeof(FleetRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("FleetResponse", typeof(FleetResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("GenPrepaidRequest", typeof(GenPrepaidRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("GenPrepaidResponse", typeof(GenPrepaidResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("MTRequest", typeof(MTRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("MTResponse", typeof(MTResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("PinlessDebitRequest", typeof(PinlessDebitRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("PinlessDebitResponse", typeof(PinlessDebitResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("PrepaidRequest", typeof(PrepaidRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("PrepaidResponse", typeof(PrepaidResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("PrivateLabelRequest", typeof(PrivateLabelRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("PrivateLabelResponse", typeof(PrivateLabelResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("RejectResponse", typeof(RejectResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("ReversalRequest", typeof(VoidTOReversalRequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("ReversalResponse", typeof(VoidTOReversalResponseDetails))]
        [System.Xml.Serialization.XmlElementAttribute("TransArmorRequest", typeof(TARequestDetails))]
        [System.Xml.Serialization.XmlElementAttribute("TransArmorResponse", typeof(TAResponseDetails))]
        public object Item
        {
            get
            {
                return this.itemField;
            }
            set
            {
                this.itemField = value;
            }
        }
    }
}
