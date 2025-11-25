namespace App.Application.Features.Auth
{
    public record RefreshTokenRequestDto
    {
        public string RefreshToken { get; set; } = default!;
    }
}
