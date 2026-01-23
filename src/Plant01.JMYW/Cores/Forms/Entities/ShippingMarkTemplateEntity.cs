namespace Plant01.WCS.Cores.Forms.Entities
{
    public class ShippingMarkTemplateEntity : CommonEntity
    {
        public int Location { get; set; }
        public string OrderNumber { get; set; }
        public string MaterialCode { get; set; }
        public string Customer { get; set; }
        public string Supplier { get; set; }
        public string ProductModel { get; set; }
        public string ProductName_1 { get; set; }
        public string ProductName_2 { get; set; }
        public string ProductName_3 { get; set; }
        public string ProductName => $"{ProductName_1}{ProductName_2}{ProductName_3}";
        public int BatchQuantity { get; set; }
        public string Level { get; set; }
        public string Voltage { get; set; }
        public string Resistance { get; set; }
        public string Capacity { get; set; }
        public string RoHS { get; set; }
        public string Remark { get; set; }
        public string TemplatePath { get; set; }
    }
}
