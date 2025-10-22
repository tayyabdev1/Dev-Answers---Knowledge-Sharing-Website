using Knowledge_Sharing_Website.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Knowledge_Sharing_Website.ViewModels
{
    public class PdfReportsViewModel
    {
        public int ReportId { get; set; }
        public int UserId { get; set; }
        public string? FileName { get; set; }
        public DateTime? GeneratedAt { get; set; } = DateTime.Now;
        public int? QuestionsAsked { get; set; }
        public int? AnswersGiven { get; set; }
        public int? TutorialsShared { get; set; }
        public string? Username { get; set; }

        public virtual User User { get; set; } = null!;

        public List<string> RecentActivities { get; set; } = new();

        public string Email { get; set; }
        public string? Bio { get; set; }
        public string? GitHubUsername { get; set; }
    }
}
