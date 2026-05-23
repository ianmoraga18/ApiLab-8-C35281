using Microsoft.EntityFrameworkCore;
using Personas.API.Models;

namespace Personas.API.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Persona> Personas { get; set; }
    }
}
