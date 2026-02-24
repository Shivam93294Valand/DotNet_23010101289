using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace DotNet_23010101289.Models
{
    public class Tickets_Status_Logs
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Tickets")]
        public int TicketId { get; set; }
        [NotNull]
        public Status OldStatus { get; set; }
        [NotNull]
        public Status NewStatus { get; set; }
        [ForeignKey("Users")]
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}