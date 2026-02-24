using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace DotNet_23010101289.Models
{
    public class Users
    {
        [Key]
        public int Id { get; set; }
        [NotNull]
        public string Name { get; set; }
        [NotNull]
        public string Email { get; set; }
        [NotNull]
        public string Password { get; set; }
        [NotNull, ForeignKey("Roles")]
        public int RoleId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}