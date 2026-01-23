namespace Plant01.WCS.Cores.Forms.Entities
{
    public class BatteryEntity : CommonEntity
    {
        public short Location { get; set; }
        public string ProductType { get; set; }
        public string PalletCode { get; set; }
        public string? ContainerCode { get; set; }
        public string Identification { get; set; }
        public short OriginalSolt { get; set; }
        public short InitialSlot { get; set; }
        public short? TransferSlot { get; set; }
        public short? FinalSlot { get; set; }
        public short? FinalLayer { get; set; }
        public string? PackResult { get; set; }
    }
}