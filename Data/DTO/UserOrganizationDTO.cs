using System.Text.Json.Serialization;
using QDR_Server.Data.Models;

namespace QDR_Server.Data.DTO
{
    // An organization as seen by one of its members: the organization plus that member's position in it
    public class UserOrganizationDTO : OrganizationDTO
    {
        // Serialized as text ("Owner", "Admin", ...) instead of the enum's number
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public required OrganizationPosition Position { get; set; }
    }
}