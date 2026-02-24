using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace DotNet_23010101289.Models
{
    public class Tickets
    {
        [Key]
        public int Id { get; set; }
        [NotNull]
        public string Title { get; set; }
        [NotNull]
        public string Description { get; set; }
        public Status Status { get; set; } = Status.Open;
        public Priority Priority { get; set; } = Priority.Medium;
        [NotNull, ForeignKey("Users")]
        public int CreatedBy { get; set; }
        [ForeignKey("Users")]
        public int? AssignTo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public enum Status
    {
        Open,
        InProgress,
        Resolved,
        Closed
    }

    public enum Priority
    {
        Low,
        Medium,
        High
    }
}