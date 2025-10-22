using System;
using System.Collections.Generic;

namespace Knowledge_Sharing_Website.Models
{
    public partial class GitHubRepository
    {
        public int RepoId { get; set; }
        public int UserId { get; set; }
        public string? RepoName { get; set; }
        public string? RepoUrl { get; set; }
        public string? Description { get; set; }
        public int? Stars { get; set; }
        public DateTime? LastSyncedAt { get; set; }
        public string? Thumbnail { get; set; }

        public virtual User User { get; set; } = null!;
    }
}
