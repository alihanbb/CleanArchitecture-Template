namespace App.Application.Features.Auth
{
    public record LoginRequestDto
    {
        public string UsernameOrEmail { get; set; } = default!;
        public string Password { get; set; } = default!;
    }
}
