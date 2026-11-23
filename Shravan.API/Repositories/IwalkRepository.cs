using Shravan.API.Models.Domain;

namespace Shravan.API.Repositories
{
    public interface IwalkRepository
    {
        Task<Walk> CreateAsync(Walk walk);
        Task<List<Walk>> GetAllAsync();
    }
}
