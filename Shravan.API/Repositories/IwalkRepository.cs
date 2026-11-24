using Microsoft.AspNetCore.Mvc;
using Shravan.API.Models.Domain;

namespace Shravan.API.Repositories
{
    public interface IwalkRepository
    {
        Task<Walk> CreateAsync(Walk walk);
        Task<List<Walk>> GetAllAsync(string? filterOn=null , string? filterQuery = null, 
            string? sortBy = null, bool isAscending = true ,  int pageNumber = 1,  int pageSie = 1000);

        Task<Walk?> GetByIdAsync(Guid id);

        Task<Walk?> UpdateAsync(Guid id, Walk walk);

        Task<Walk?> DeleteAsync(Guid id);
    }
}
