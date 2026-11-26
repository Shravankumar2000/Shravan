using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shravan.API.Models.DTO;

namespace Shravan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        //POST: /api/images/upload

        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto request) 
        {
            ValidateFileUpload(request);

            if (ModelState.IsValid) 
            {
                //user repository t upload image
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
