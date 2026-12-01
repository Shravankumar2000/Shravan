using Shravan.API.Data;
using Shravan.API.Models.Domain;

namespace Shravan.API.Repositories
{
    public class LocalImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly NZWalksDbContext nZWalksDbContext;

        public LocalImageRepository(
            IWebHostEnvironment webHostEnvironment,
            IHttpContextAccessor httpContextAccessor,
            NZWalksDbContext nZWalksDbContext)
        {
            this.webHostEnvironment = webHostEnvironment;
            this.httpContextAccessor = httpContextAccessor;
            this.nZWalksDbContext = nZWalksDbContext;
        }

        public async Task<Image> upload(Image image)
        {
            if (image.File == null)
            {
                throw new ArgumentException("Image file is required.", nameof(image));
            }

            var httpContext = httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("HTTP context is unavailable.");

            var imagesDirectory = Path.Combine(
                webHostEnvironment.ContentRootPath,
                "Images");

            Directory.CreateDirectory(imagesDirectory);

            var localFilePath = Path.Combine(
                imagesDirectory,
                $"{image.FileName}{image.FileExtension}");

            using var stream = new FileStream(
                localFilePath,
                FileMode.Create);

            await image.File.CopyToAsync(stream);

            var urlFilePath =
                $"{httpContext.Request.Scheme}://{httpContext.Request.Host}" +
                $"{httpContext.Request.PathBase}/Images/{image.FileName}{image.FileExtension}";

            image.FilePath = urlFilePath;

            await nZWalksDbContext.Images.AddAsync(image);
            await nZWalksDbContext.SaveChangesAsync();

            return image;
        }
    }
}