namespace Countersign.Core.Entities
{
    public enum AssetStatus
    {
        Operational,
        Down,
        UnderMaintenance,
        Retired
    }
    public class Asset
    {
        public Guid Id { get; set; }
        public required Guid SiteId { get; set; }
        public Site? Site { get; set; }
        public required string SerialNumber { get; set; }
        public required string Name { get; set; }
        public required string Type { get; set; }
        public AssetStatus Status { get; set; } = AssetStatus.Operational;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}