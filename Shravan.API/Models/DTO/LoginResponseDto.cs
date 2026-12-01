namespace Shravan.API.Models.DTO
{
    public class LoginResponseDto
    {
        public bool RequiresTwoFactor { get; set; }

        public string? Channel { get; set; }

        public string? DestinationHint { get; set; }

        public string? JwtToken { get; set; }
    }
}