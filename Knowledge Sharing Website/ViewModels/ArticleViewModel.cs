using Knowledge_Sharing_Website.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Knowledge_Sharing_Website.ViewModels
{
    public class ArticleViewModel
    {
        public int ArticleId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = null!;
        public string? Content { get; set; }
        public string? Category { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? ImagePath1 { get; set; }
        public string? ImagePath2 { get; set; }
        public string? Summary { get; set; }

        public virtual User User { get; set; } = null!;
    }
}
