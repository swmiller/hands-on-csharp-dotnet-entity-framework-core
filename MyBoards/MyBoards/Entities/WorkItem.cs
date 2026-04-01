using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyBoards.Entities
{
    public class WorkItem
    {
        public int Id { get; set; }
        public string Area { get; set; }
        public string IterationPath { get; set; }
        public int Priority { get; set; }

        // Epic
        public  DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Issue
        public decimal Effort { get; set; }

        // Task
        public string Activity { get; set; }
        public decimal  RemainingWork { get; set; }

        public string Type { get; set; }

        public ICollection<Comment> Comments { get; set; } = [];

        public User Author { get; set; }
        public int AuthorId { get; set; }

        public ICollection<WorkItemTag> WorkItemTags { get; set; } = [];

        public WorkItemState State { get; set; }
        public int StateId { get; set; }
    }
}
