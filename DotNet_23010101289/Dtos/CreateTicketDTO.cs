using DotNet_23010101289.Models;
using System.Diagnostics.CodeAnalysis;

namespace DotNet_23010101289.Dtos
{
    public class CreateTicketDTO
    {
        [NotNull]
        public string Title { get; set; }
        [NotNull]
        public string Description { get; set; }
        [NotNull]
        public Priority Priority { get; set; }
    }
}