using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shravan.API.Models.Domain;
using Shravan.API.Models.DTO;
using Shravan.API.Repositories;

namespace Shravan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository imageRepository;

        public ImagesController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }
        //POST: /api/images/upload

        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto request) 
        {
            ValidateFileUpload(request);

            if (ModelState.IsValid)
            {
                //Convert Dto to Domain model
                var imageDomainMoel = new Image
                {
                    File = request.File,
                    FileExtension = Path.GetExtension(request.File.FileName),
                    FileSize = request.File.Length,
                    FileName = request.FileName,
                    FileDescription = request.FileDescription,

                };

                //user repository t upload image

                await imageRepository.upload(imageDomainMoel);
                return Ok(imageDomainMoel);
            }
            return BadRequest(ModelState);
        }

        private void ValidateFileUpload(ImageUploadRequestDto request)
        {
            var allowedExtensions = new string[] {".jpg", ".jped", ".png" };

            if (! allowedExtensions.Contains(Path.GetExtension(request.File.FileName))) 
            {
                ModelState.AddModelError("file", "Unsupported file extension");
            }
            if (request.File.Length > 10485760) 
            {
                ModelState.AddModelError("file", "Unsupported file sixe more than 10MB please add below 10MB");
            }
        }
    }
}
