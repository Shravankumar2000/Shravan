using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shravan.API.Models.Domain;

namespace Shravan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {   //GET all regions
        //GET  : https://localhost:7105/api/regions

        [HttpGet]
        public IActionResult GetAll() 
        {
            var regions = new List<Region>
            {
                new Region{Id = Guid.NewGuid(),Name = "Auckland " ,Code = "AKL", RegionImageUrl = "https://www.pexels.com/photo/aerial-view-of-auckland-skyline-with-harbor-bridge-32947327/" },
                new Region{Id = Guid.NewGuid(),Name = "Wellington", Code = "WLG", RegionImageUrl = "https://images.pexels.com/photos/4350631/pexels-photo-4350631.jpeg" }
            };

            return Ok(regions);
        }


    }
}
