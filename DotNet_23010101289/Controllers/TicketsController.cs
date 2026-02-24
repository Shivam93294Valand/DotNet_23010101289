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
    public class TicketsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TicketsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "User, Manager")]
        [HttpPost]
        public async Task<ActionResult> CreateTicket(CreateTicketDTO ticketDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ticket = new Tickets
            {
                Title = ticketDto.Title,
                Description = ticketDto.Description,
                Priority = ticketDto.Priority
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return Ok(ticket);
        }

        [Authorize(Roles = "User, Manager, Support")]
        [HttpGet]
        public async Task<ActionResult> GetTickets()
        {
            var tickets = await _context.Tickets.ToListAsync();
            return Ok(tickets);
        }

        [Authorize(Roles = "Manager, Support")]
        [HttpPatch("{id}/assign")]
        public async Task<ActionResult> AssignTicket(int id, AssignDTO assign)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return BadRequest("Ticket Not Found.");
            ticket.AssignTo = assign.UserID;
            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();
            return Ok(ticket);
        }

        [Authorize(Roles = "Manager, Support")]
        [HttpPatch("{id}/status")]
        public async Task<ActionResult> ChangeStatus(int id, UpdateStatusDTO updateStatus)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return BadRequest("Ticket Not Found.");
            var statusLog = new Tickets_Status_Logs
            {
                TicketId = ticket.Id,
                OldStatus = ticket.Status,
                NewStatus = updateStatus.Status,
                CreatedBy = ticket.CreatedBy
            };

            ticket.Status = updateStatus.Status;
            _context.Tickets.Update(ticket);
            _context.Tickets_Status_Logs.Add(statusLog);
            await _context.SaveChangesAsync();
            return Ok(ticket);
        }

        [Authorize(Roles = "Manager")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null) return BadRequest("Ticket Not Found.");
            _context.Remove(ticket);
            await _context.SaveChangesAsync();
            return Ok("Ticket Deleted Successfully.");
        }
    }
}