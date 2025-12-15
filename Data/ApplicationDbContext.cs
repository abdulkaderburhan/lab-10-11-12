using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Lab10_11_12.Models;

namespace Lab10_11_12.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Lab10_11_12.Models.Book> Book { get; set; } = default!;
    }
}
