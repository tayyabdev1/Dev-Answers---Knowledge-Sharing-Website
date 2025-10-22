using System;
using System.Collections.Generic;

namespace Knowledge_Sharing_Website.Models
{
    public partial class Pdfreport
    {
        public int ReportId { get; set; }
        public int UserId { get; set; }
        public string? FileName { get; set; }
        public DateTime? GeneratedAt { get; set; }
        public int? QuestionsAsked { get; set; }
        public int? AnswersGiven { get; set; }
        public int? TutorialsShared { get; set; }
        public string? Username { get; set; }

        public virtual User User { get; set; } = null!;
    }
}
