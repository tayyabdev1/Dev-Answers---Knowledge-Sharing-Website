using System;
using System.Collections.Generic;

namespace Knowledge_Sharing_Website.Models
{
    public partial class Article
    {
        public int ArticleId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = null!;
        public string? Content { get; set; }
        public string? Category { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? ImagePath1 { get; set; }
        public string? Summary { get; set; }

        public virtual User User { get; set; } = null!;
    }
}
