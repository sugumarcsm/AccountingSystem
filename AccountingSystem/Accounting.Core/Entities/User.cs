namespace Accounting.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public string? Role { get; set; } // Admin / Staff / Auditor
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
