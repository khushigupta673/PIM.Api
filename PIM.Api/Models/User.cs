namespace PIM.Api.Models
{
    public class User
    {


        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        // Extra for join result
        public string RoleName { get; set; } = "";


    }
}
