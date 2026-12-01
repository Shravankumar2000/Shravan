using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shravan.API.Models.Entities;

namespace Shravan.API.Data
{
    public class NZWalksAuthDbContext : IdentityDbContext
    {
        public DbSet<UserOtp> UserOtps { get; set; } = null!;
        public NZWalksAuthDbContext(DbContextOptions <NZWalksAuthDbContext>options) : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var readerRoleId =  "ABFBD153-3152-4CBF-A4FA-9F6EB3E5E0DC";
            var writeRoleId = "AB6B408C-F516-4507-B819-8AD467DCCD57";


            var roles = new List<IdentityRole>
            {
                new IdentityRole 
                {
                    Id = readerRoleId,
                    ConcurrencyStamp = readerRoleId,
                    Name = "Reader",
                    NormalizedName = "Reader".ToUpper()
                },
                new IdentityRole
        {
                    Id = writeRoleId,
                    ConcurrencyStamp = writeRoleId,
                    Name = "Writer",
                    NormalizedName = "Writer".ToUpper()
                }
                
            };

            builder.Entity<IdentityRole>().HasData(roles);

            builder.Entity<UserOtp>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.UserId).HasMaxLength(450).IsRequired();
                entity.Property(x => x.Purpose).HasMaxLength(50).IsRequired();
                entity.Property(x => x.Channel).HasMaxLength(20).IsRequired();
                entity.Property(x => x.CodeHash).HasMaxLength(256).IsRequired();

                entity.HasOne<IdentityUser>()
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => new { x.UserId, x.Purpose, x.Channel });
                entity.HasIndex(x => x.ExpiresAtUtc);
            });
        }
    }
}
