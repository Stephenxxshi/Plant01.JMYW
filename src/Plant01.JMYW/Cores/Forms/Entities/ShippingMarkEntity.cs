namespace Plant01.WCS.Cores.Forms.Entities
{
    public class ShippingMarkEntity : ShippingMarkTemplateEntity
    {
        public string BoxNumber { get; set; }
        public string ContainerCode { get; set; }
        public int GroupNumber { get; set; }
        public string ProductionDate { get; set; }
        public int PackingQuantity { get; set; }
        public bool IsPrinted { get; set; }
    }
}
