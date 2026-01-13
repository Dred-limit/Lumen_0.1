using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Lumen.Models;

namespace Lumen.Data
{
    public class LumenContext : DbContext
    {
        public LumenContext (DbContextOptions<LumenContext> options)
            : base(options)
        {
        }

        public DbSet<Lumen.Models.Collection> Collection { get; set; } = default!;
    }
}
