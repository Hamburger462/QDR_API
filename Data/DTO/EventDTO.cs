namespace QDR_Server.Data.DTO
{
    public interface IEventInfo
    {
        string? Name { get; }
        string? Description { get; }
        string? Location { get; }
    }

    public class EventDTO
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required DateTime Date { get; set; }
        public required string Location { get; set; }
        public required DateTime CreatedAt { get; set; }
    }
    public class CreateEventDTO : IEventInfo
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required DateTime Date { get; set; }
        public required string Location { get; set; }
        public required Guid OrganizationID { get; set; }
    }
    public class UpdateEventDTO : IEventInfo
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime? Date { get; set; }
        public string? Location { get; set; }
    }
}