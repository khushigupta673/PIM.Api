namespace PIM.Api.Dtos
{
    public class UsersDto
    {


        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }


    }


    public record CreateUserCommand
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // plain password comes from UI, we hash it before saving
        public string Password { get; set; } = string.Empty;

        public int RoleId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public record UpdateUserCommand
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // optional: if provided, we re-hash and update
        public string? NewPassword { get; set; }

        public int RoleId { get; set; }
        public bool IsActive { get; set; }
    }

}
