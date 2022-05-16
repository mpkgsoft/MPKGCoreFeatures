namespace MPKGSoft.AspNetCore
{
    public class LoginUser
    {
        public long UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string ProfileImageUrl { get; set; } = null!;
        public int RoleId { get; set; }
        public string Role { get; set; } = null!;
    }
}
