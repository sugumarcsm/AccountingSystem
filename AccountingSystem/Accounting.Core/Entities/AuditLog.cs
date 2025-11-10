using System;

namespace Accounting.Core.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string? EntityName { get; set; }
        public int EntityId { get; set; }
        public string? ActionType { get; set; } // Create / Update / Delete
        public string? PerformedBy { get; set; }
        public DateTime PerformedAt { get; set; } = DateTime.UtcNow;
        public string? Changes { get; set; }
    }
}
