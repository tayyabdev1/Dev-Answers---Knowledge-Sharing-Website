using Knowledge_Sharing_Website.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Knowledge_Sharing_Website.ViewModels
{
    public class AnswersViewModel
    {
        public int AnswerId { get; set; }
        public int QuestionId { get; set; }
        public int UserId { get; set; }

        [Required (ErrorMessage = "Answer content is required")]
        public string? Content { get; set; }
        public bool? IsAccepted { get; set; }
        public DateTime? CreatedAt { get; set; }

        public virtual Question? Question { get; set; }
        public virtual User? User { get; set; }
    }
}
