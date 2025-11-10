namespace Accounting.Core.Entities
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // navigation
        public ICollection<User>? Users { get; set; }
    }
}
