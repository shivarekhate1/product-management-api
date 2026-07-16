using System.Text.Json.Serialization;

namespace Application.DTOs.Auth
{
    public class LoginResponse
    {
        public string Username { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string Token { get; set; } = null!;
        
        [JsonIgnore]
        public string RefreshToken { get; set; } = null!;
    }
}
