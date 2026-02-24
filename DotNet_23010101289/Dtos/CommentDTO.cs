using System.Diagnostics.CodeAnalysis;

namespace DotNet_23010101289.Dtos
{
    public class CommentDTO
    {
        public int UserId { get; set; }
        [NotNull]
        public string Comment { get; set; }
    }
}