using Microsoft.EntityFrameworkCore;
using Shravan.API.Models.Domain;
using System.Security.Cryptography.X509Certificates;

namespace Shravan.API.Data
{
       
    public class NZWalksDbContext:DbContext
    {
        public NZWalksDbContext(DbContextOptions dbContextOptions):base(dbContextOptions)
        { 
            
        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }

    }
}
