using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AtividadePII.Models;

namespace AtividadePII.Data
{
    public class AtividadePIIContext : DbContext
    {
        public AtividadePIIContext (DbContextOptions<AtividadePIIContext> options)
            : base(options)
        {
        }

        public DbSet<AtividadePII.Models.Produto> Produto { get; set; } = default!;
    }
}
