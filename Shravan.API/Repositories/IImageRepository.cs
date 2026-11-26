using Shravan.API.Models.Domain;

namespace Shravan.API.Repositories
{
    public interface IImageRepository
    {
        Task<Image> upload(Image image);
    }
}
