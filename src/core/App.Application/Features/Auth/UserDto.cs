namespace App.Application.Features.Auth
{
    public record UserDto
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public bool IsActive { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public List<string> Roles { get; set; } = new();
        public DateTime Created { get; set; }
    }
}
