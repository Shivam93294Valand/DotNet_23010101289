using DotNet_23010101289.Dtos;
using DotNet_23010101289.Migrations;
using DotNet_23010101289.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace DotNet_23010101289.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Manager")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Users>>> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        [Authorize(Roles = "Manager")]
        [HttpPost]
        public async Task<ActionResult<Users>> CreateUser(CreateUserDTO user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var newUser = new Users
            {
                Name = user.Name,
                Email = user.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(user.Password),
                RoleId = (int)user.RoleId,
                CreatedAt = DateTime.Now
            };
            _context.Add(newUser);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAllUsers), new { id = newUser.Id }, newUser);
        }
    }
}