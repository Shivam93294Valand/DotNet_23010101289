using DotNet_23010101289.Models;
using System.Diagnostics.CodeAnalysis;

namespace DotNet_23010101289.Dtos
{
    public class UpdateStatusDTO
    {
        [NotNull]
        public Status Status { get; set; }
    }
}