using DotNet_23010101289.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNet_23010101289.Migrations
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<Tickets> Tickets { get; set; }
        public DbSet<Ticket_Comments> Ticket_Comments { get; set; }
        public DbSet<Tickets_Status_Logs> Tickets_Status_Logs { get; set; }

        internal async Task FindAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}