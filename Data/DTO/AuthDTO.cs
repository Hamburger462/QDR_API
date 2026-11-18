namespace QDR_Server.Data.DTO
{
    public interface IAuthCred
    {
        string Email { get; set; }
        string Password { get; set; }
    }
    public class LoginDTO : IAuthCred
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class RegisterDTO : IAuthCred
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string Username { get; set; }
    }
}
