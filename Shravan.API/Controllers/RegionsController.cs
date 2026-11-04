using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shravan.API.Data;
using Shravan.API.Models.Domain;

namespace Shravan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;

        public RegionsController(NZWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        //GET all regions
        //GET  : https://localhost:7105/api/regions

        [HttpGet]
        public IActionResult GetAll() 
        {
            var regions = dbContext.Regions.ToList();
            return Ok(regions);
        }
       


    }
}
