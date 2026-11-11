namespace QDR_Server.Data.Models
{
    public enum VisibilityLevels
    {
        Public,
        Private,
        MembersOnly
    }
    public class Event
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Name { get; set; }
        public string Description { get; set; } = string.Empty;

        public List<Category> Categories { get; set; } = new List<Category>();
        public string Location { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Ongoing";
        public VisibilityLevels Visibility { get; set; } = VisibilityLevels.Public;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Organization? Organization { get; set; }
        public Guid OrganizationID { get; set; }
    }
}
