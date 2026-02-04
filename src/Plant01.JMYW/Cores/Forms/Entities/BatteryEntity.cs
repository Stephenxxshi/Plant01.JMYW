namespace Plant01.WCS.Cores.Forms.Entities
{
    public class BatteryEntity : CommonEntity
    {
        public int Location { get; set; }
        public string ProductType { get; set; }
        public string PalletCode { get; set; }
        public string? ContainerCode { get; set; }
        public string Identification { get; set; }
        public int OriginalSolt { get; set; }
        public int InitialSlot { get; set; }
        public int? TransferSlot { get; set; }
        public int? FinalSlot { get; set; }
        public int? FinalLayer { get; set; }
        public string? PackResult { get; set; }
    }
}