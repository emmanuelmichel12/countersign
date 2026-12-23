namespace Countersign.Core.Entities
{
    public enum SeverityStatus
    {
        Low,
        Medium,
        High,
        Critical
    }

    public enum IncidentStatus
    {
        Open,
        Investigating,
        PendingApproval,
        Approved,
        Resolved,
        Closed
    }
    public class Incident
    {
        public Guid Id { get; set; }
        public required Guid? AssetId { get; set; }
        public required Guid ReportedBy { get; set; }
        public Guid AssignedTo { get; set; }
        public required SeverityStatus Severity { get; set; }
        public IncidentStatus Status { get; set; } = IncidentStatus.Open;
        public required string Description { get; set; }
        public string? ResolutionNotes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}