namespace Jwt.Models
{
    public class ApiUser
    {
        public int Id { get; set; }
        public string? Username { get; set; }

        public string? Password { get; set; }

        public string? Role { get; set; }
    }
}
