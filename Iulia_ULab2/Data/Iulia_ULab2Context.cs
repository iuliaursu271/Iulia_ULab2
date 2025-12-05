using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Iulia_ULab2.Models;

namespace Iulia_ULab2.Data
{
    public class Iulia_ULab2Context : DbContext
    {
        public Iulia_ULab2Context (DbContextOptions<Iulia_ULab2Context> options)
            : base(options)
        {
        }

        public DbSet<Iulia_ULab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Iulia_ULab2.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Iulia_ULab2.Models.Genre> Genre { get; set; } = default!;
    }
}
