using Capstone.Models;

namespace Capstone.DTOs
{
    public class LoginRespondDto
    {
        public string? Username {  get; set; }
        public string? AccessToken { get; set; }
        public int ExpiresIn { get; set; }
        public User User { get; set; }
        public string message { get; set; }
    }
}
