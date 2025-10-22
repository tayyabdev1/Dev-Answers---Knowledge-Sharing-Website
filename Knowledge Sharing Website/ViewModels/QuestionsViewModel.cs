using Knowledge_Sharing_Website.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Knowledge_Sharing_Website.ViewModels
{
    public class QuestionsViewModel
    {
        public int QuestionId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? Tags { get; set; }
        public DateTime? CreatedAt { get; set; }
        public virtual User? User { get; set; }
        public virtual ICollection<Answer>? Answers { get; set; }
    }
}
