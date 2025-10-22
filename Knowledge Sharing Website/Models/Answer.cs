using System;
using System.Collections.Generic;

namespace Knowledge_Sharing_Website.Models
{
    public partial class Answer
    {
        public int AnswerId { get; set; }
        public int QuestionId { get; set; }
        public int UserId { get; set; }
        public string? Content { get; set; }
        public bool? IsAccepted { get; set; }
        public DateTime? CreatedAt { get; set; }

        public virtual Question Question { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
