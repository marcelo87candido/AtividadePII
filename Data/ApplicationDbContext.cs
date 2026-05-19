using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AtividadePII.Models;

namespace AtividadePII.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<AtividadePII.Models.Produto> Produto { get; set; } = default!;
    }

    
    }
