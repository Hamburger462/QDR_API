namespace QDR_Server.Data.DTO
{
    public interface IOrgInfo
    {
        string? Name { get; }
        string? Description { get; }
        string? Email { get; }
    }

    public class OrganizationDTO
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required string Email { get; set; }
        public bool isVerified { get; set; } = false;
    }
    public class CreateOrgDTO : IOrgInfo
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required string Email { get; set; }
    }
    public class UpdateOrgDTO : IOrgInfo
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
    }
}