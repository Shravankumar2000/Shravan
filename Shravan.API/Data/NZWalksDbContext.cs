using Microsoft.EntityFrameworkCore;
using Shravan.API.Models.Domain;
using System.Security.Cryptography.X509Certificates;

namespace Shravan.API.Data
{
       
    public class NZWalksDbContext:DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions):base(dbContextOptions)
        { 
            
        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // seed data for difficulty
            //Easy , Medium , Hard

            var Difficulties = new List<Difficulty>()
            {
                new Difficulty(){Id= Guid.Parse("a2aa9a33-9cb3-440e-8492-0ff4506f10fb") , Name = " Easy" },
                new Difficulty(){Id=Guid.Parse("0c4ce227-e145-4628-b642-e530bc048583"), Name = "Medium" },
                new Difficulty (){Id = Guid.Parse("014eca0b-3ef9-4794-8c9e-d0f8f6eb394b"), Name = "Hard"}
            };
            //seed difficulties to database
            modelBuilder.Entity<Difficulty>().HasData(Difficulties);


            //Seed data for regions
            var Regions = new List<Region>()
            {
                new Region {Id = Guid.Parse("14ab4594-e459-400e-92d2-1dc809154021"), Name = "Auckland", Code = "AKL", RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/c/c9/Auckland_skyline_-_May_2024_%282%29.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original"},
                new Region {Id = Guid.Parse("b0b61450-37dc-473e-9b8d-0591e6077149"), Name = "Northland", Code = "NTl", RegionImageUrl = null},
                new Region {Id = Guid.Parse("353be70a-dc76-4524-9b7a-3c78fa2d7a14"), Name = "Bay Of Plenty", Code = "BOP", RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/c/c9/Auckland_skyline_-_May_2024_%282%29.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original"},
                new Region {Id = Guid.Parse("de6d62b1-04f9-46f8-950b-20c8e2ae72d0"), Name = "Wellington", Code = "WGN", RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/c/c9/Auckland_skyline_-_May_2024_%282%29.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original"},
                new Region {Id = Guid.Parse("b4d40471-03d9-41cf-a802-e7e02bc4c7b3"), Name = "Nelson", Code = "NSN", RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/c/c9/Auckland_skyline_-_May_2024_%282%29.jpg?utm_source=en.wikipedia.org&utm_campaign=index&utm_content=original"},
                new Region {Id = Guid.Parse("018fe31e-98a7-420b-827f-358bef73c7c4"), Name = "Southland", Code = "STL", RegionImageUrl = null},
            };

            modelBuilder.Entity<Region>().HasData(Regions); 
        }
    }
}
