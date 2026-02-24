using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace DotNet_23010101289.Models
{
    public class Ticket_Comments
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Tickets")]
        public int TicketId { get; set; }
        [ForeignKey("Users")]
        public int UserId { get; set; }
        [NotNull]
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}