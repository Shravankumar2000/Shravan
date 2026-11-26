using System.ComponentModel.DataAnnotations.Schema;

namespace Shravan.API.Models.Domain
{
    public class Image
    {
        public Guid id { get; set; }

        [NotMapped]
        public IFormFile File { get; set; }

        public string FileName { get; set; }

        public string? FileDescription { get; set; }

        public string FileExtension { get; set; }

        public string FileSize { get; set; }

        public string FilePath { get; set; }
    }
}
