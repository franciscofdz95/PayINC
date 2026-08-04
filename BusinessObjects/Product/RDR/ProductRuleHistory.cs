namespace PaymentXP.BusinessObjects
{
    public class ProductRuleHistory
    {
        public ePortals Portal { get; set; }
        public int MerchantId { get; set; }
        public ProductRuleHistoryFilter FilterId { get; set; }
        public int FieldId { get; set; }
        public string FieldName { get; set; }
        public string Action { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string UserCreated { get; set; }
    }
}
