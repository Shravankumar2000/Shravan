using Microsoft.EntityFrameworkCore;
using Shravan.API.Data;
using Shravan.API.Models.Domain;

namespace Shravan.API.Repositories
{
    public class SQLWalkRepository : IwalkRepository
    {
        private readonly NZWalksDbContext dbContext;

        public SQLWalkRepository(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Walk> CreateAsync(Walk walk)
        {
            await dbContext.AddAsync(walk);
            await dbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<List<Walk>> GetAllAsync()
        {
           return await dbContext.Walks.Include("Difficulty").Include("Region").ToListAsync();

        }
    }
}
