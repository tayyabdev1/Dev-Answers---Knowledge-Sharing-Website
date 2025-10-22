using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Knowledge_Sharing_Website.ViewModels
{
    public class UserViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Role { get; set; }
        public string? ProfilePic { get; set; }
        public string? Bio { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? GitHubUsername { get; set; }
        public bool? IsEmailConfirmed { get; set; }
        public string? EmailVerificationToken { get; set; }
    }
}
