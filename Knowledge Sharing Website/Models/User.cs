using System;
using System.Collections.Generic;

namespace Knowledge_Sharing_Website.Models
{
    public partial class User
    {
        public User()
        {
            ActivityLogs = new HashSet<ActivityLog>();
            Answers = new HashSet<Answer>();
            Articles = new HashSet<Article>();
            GitHubRepositories = new HashSet<GitHubRepository>();
            Pdfreports = new HashSet<Pdfreport>();
            Questions = new HashSet<Question>();
        }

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

        public virtual ICollection<ActivityLog> ActivityLogs { get; set; }
        public virtual ICollection<Answer> Answers { get; set; }
        public virtual ICollection<Article> Articles { get; set; }
        public virtual ICollection<GitHubRepository> GitHubRepositories { get; set; }
        public virtual ICollection<Pdfreport> Pdfreports { get; set; }
        public virtual ICollection<Question> Questions { get; set; }
    }
}
