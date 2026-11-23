using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shravan.API.Models.Domain;
using Shravan.API.Models.DTO;
using Shravan.API.Repositories;

namespace Shravan.API.Controllers
{
    // /api/walks
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IwalkRepository walkRepository;

        public WalksController(IMapper mapper, IwalkRepository walkRepository)
        {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
            
        }
        //Create Walk
        //POST: /api/walks

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] AddWalkRequestDto addWalkRequestDto) 
        {
            //Map Dto to domain model
            var WalkDomainModel = mapper.Map<Walk>(addWalkRequestDto);
            await walkRepository.CreateAsync(WalkDomainModel);

            //Map Domain to DTO
            return Ok(mapper.Map<WalkDto>(WalkDomainModel));
        }

        [HttpGet]


        //GET Walks
        //GET: /api/walks
        public async Task<IActionResult> GetAllAsync() 
        {
            var walksDomainModel = await walkRepository.GetAllAsync();

            //map domian model to dto
            return Ok(mapper.Map<List<WalkDto>>(walksDomainModel));
        }


    }
}
