using DotNet_23010101289.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace DotNet_23010101289.Dtos
{
    public class CreateUserDTO
    {
        [NotNull]
        public string Name { get; set; }
        [EmailAddress, NotNull]
        public string Email { get; set; }
        [NotNull]
        public string Password { get; set; }
        [NotNull]
        public RoleName RoleId { get; set; }
    }
}