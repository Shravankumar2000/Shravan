using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shravan.API.CustomActionFilters;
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
        [ValidateModel]
        [Authorize(Roles = "Writer")]

        public async Task<IActionResult> CreateAsync([FromBody] AddWalkRequestDto addWalkRequestDto) 
        {
          //  if (ModelState.IsValid)   // added validate model attribute at top and removed if else.
          //  {
                //Map Dto to domain model
                var WalkDomainModel = mapper.Map<Walk>(addWalkRequestDto);
                await walkRepository.CreateAsync(WalkDomainModel);

                //Map Domain to DTO
                return Ok(mapper.Map<WalkDto>(WalkDomainModel));
          //  }
          //  else 
          //  {
          //      return BadRequest(ModelState);
          //  }
               
        }

        [HttpGet]
        [Authorize(Roles = "Reader,Writer")]


        //GET Walks
        //GET: /api/walks?filterOn=Name&filterQuery=Track=TrackingSortBy=Name&Isascending=True&pageNumber=1&pageSize=10
        public async Task<IActionResult> GetAllAsync([FromQuery] string? filterOn, string? filterQuery,
            [FromQuery] string? sortBy, [FromQuery] bool? isAscending,
            [FromQuery] int pageNumber=1 , [FromQuery] int pageSie=1000) 

        {
            var walksDomainModel = await walkRepository.GetAllAsync(filterOn, filterQuery, sortBy , 
                isAscending ?? true, pageNumber, pageSie);

            //craete an exception

           // throw new Exception("This is a demo test global exception ");    

            //map domian model to dto
            return Ok(mapper.Map<List<WalkDto>>(walksDomainModel));
        }


        //GET Walk by ID
        //GET: /api/walks/{id}

        [HttpGet]
        [Route("{id:guid}")]
        [Authorize(Roles = "Reader,Writer")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] Guid id)
        {
            var walksDomainModel = await walkRepository.GetByIdAsync(id);

            if (walksDomainModel == null) 
            {
                return NotFound();
            }

            //mapping domain model to dto
            return Ok(mapper.Map<WalkDto>(walksDomainModel));

        }

        //update walk by id 
        //PUT: /api/walks/{id}

        [HttpPut]
        [Route("{id:guid}")]
        [ValidateModel]   //added validate model attribute at top and removed if else.
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid id, UpdateWalkRequestDto updateWalkRequestDto)
        {
           
             //Map DTO to domian model
            var walksDomainModel = mapper.Map<Walk>(updateWalkRequestDto);

            var updatedWalkDomainModel = await walkRepository.UpdateAsync(id, walksDomainModel);
            if (updatedWalkDomainModel == null)
            {
                return NotFound();
            }
            //map domian to dto
            return Ok(mapper.Map<WalkDto>(updatedWalkDomainModel));


        }


        //Delete a walk by id
        //DELETE : /api/walks/{id}

        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid id) 
        {
           var deletedWalkDomainModel =  await walkRepository.DeleteAsync(id);

            if (deletedWalkDomainModel == null) 
            {
                return NotFound();
            }

            //map domain to dto
            return Ok(mapper.Map<WalkDto>(deletedWalkDomainModel));
        }
    }
}
