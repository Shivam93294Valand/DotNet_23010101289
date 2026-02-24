using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace DotNet_23010101289.Models
{
    public class Roles
    {
        [Key]
        public int Id { get; set; }

        [NotNull]
        public RoleName Name { get; set; }
    }

    public enum RoleName
    {
        Manager,
        Support,
        User
    }
}