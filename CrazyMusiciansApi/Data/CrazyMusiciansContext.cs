using System.Collections.Generic;
using CrazyMusiciansApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CrazyMusiciansApi.Data
{
    public class CrazyMusiciansContext : DbContext
    {
        public CrazyMusiciansContext(DbContextOptions<CrazyMusiciansContext> options)
        : base(options) { }

        public DbSet<Musician> Musicians { get; set; }
    }
}
