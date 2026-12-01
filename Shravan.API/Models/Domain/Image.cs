using System.ComponentModel.DataAnnotations.Schema;

namespace Shravan.API.Models.Domain
{
    public class Image
    {
        public Guid id { get; set; }

        // Used only during image upload. Not stored in the database.
        [NotMapped]
        public IFormFile File { get; set; } = null!;

        public string FileName { get; set; } = string.Empty;

        public string? FileDescription { get; set; }

        public string FileExtension { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public string FilePath { get; set; } = string.Empty;
    }
}