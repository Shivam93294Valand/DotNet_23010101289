using DotNet_23010101289.Dtos;
using DotNet_23010101289.Migrations;
using DotNet_23010101289.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotNet_23010101289.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("Ticket/{id}/Comments")]
        public async Task<ActionResult> AddComment([FromBody] CommentDTO comment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var newTicket = new Ticket_Comments
            {
                UserId = comment.UserId,
                Comment = comment.Comment,
            };

            _context.Ticket_Comments.Add(newTicket);
            await _context.SaveChangesAsync();
            return Ok(newTicket);
        }

        [HttpGet("{id}/Comments")]
        public async Task<ActionResult> GetComments(int id)
        {
            var comments = await _context.Ticket_Comments.Where(c => c.TicketId == id).ToListAsync();
            return Ok(comments);
        }

        [Authorize(Roles = "Manager, User")]
        [HttpPatch("{id}")]
        public async Task<ActionResult> UpdateComments(int id, [FromBody] CommentDTO comment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var Updatedcommnet = await _context.Ticket_Comments.FindAsync(id);
            if (Updatedcommnet == null) return NotFound("Comment not found.");
            Updatedcommnet.Comment = comment.Comment;
            _context.Ticket_Comments.Update(Updatedcommnet);
            await _context.SaveChangesAsync();
            return Ok(Updatedcommnet);
        }

        [Authorize("Manager, User")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteComment(int id)
        {
            var comment = await _context.Ticket_Comments.FindAsync(id);
            if (comment == null) return NotFound("Comment not found.");
            _context.Ticket_Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return Ok(comment);
        }
    }
}