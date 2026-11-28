using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shravan.API.CustomActionFilters;
using Shravan.API.Data;
using Shravan.API.Models.Domain;
using Shravan.API.Models.DTO;
using Shravan.API.Repositories;
using System.Text.Json;

namespace Shravan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;

        public RegionsController(NZWalksDbContext dbContext , IRegionRepository regionRepository, IMapper mapper, ILogger<RegionsController> logger)
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }
        //GET all regions
        //GET  : https://localhost:7105/api/regions

        [HttpGet]
        [Authorize(Roles = "Reader,Writer")]
        public async Task<IActionResult> GetAll()
        {

            try
            {
                logger.LogInformation("GetAllRegions Action Method was called");

                //Get Data From DataBase - Domain Models
                var regionsDomain = await regionRepository.GetAllAsync();

                //Map Domain Models to DTOs

                /* var regionsDTO = new List<RegionDto>();
                 foreach (var region in regionsDomain)
                 {
                     regionsDTO.Add(new RegionDto()
                     {
                         Id = region.Id,
                         Code = region.Code,
                         Name = region.Name,
                         RegionImageUrl = region.RegionImageUrl
                     });
                 } */

                //Return DTOs Using AutoMapper to map Domain Models to DTOs

                logger.LogInformation("Finished GetAllRegions request with data: {RegionsData}", JsonSerializer.Serialize(regionsDomain));

                return Ok(mapper.Map<List<RegionDto>>(regionsDomain));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while executing GetAllRegions: {ErrorMessage}", ex.Message);
                throw;
            }


            // logger.LogInformation("GetAll Action Method was called");

            // logger.LogWarning("GetAll Action Method might take a long time to execute");




        }

        // GET Single Region 
        ////GET  : https://localhost:7105/api/regions/{id}
        [HttpGet]
        [Route("{id:guid}")]
        [Authorize(Roles = "Reader,Writer")]

        public async Task<IActionResult>  GetById([FromRoute] Guid id)
        {
            //var regions = dbContext.Regions.Find(id);
            //Get Region Domain model from database
            var regionsDomain = await regionRepository.GetByIdAsync(id);
            if (regionsDomain == null)
            {
                return NotFound();
            }

           /* //Convert region domain model to DTO
            var regionsDTO = new RegionDto()
            {
                Id = regionsDomain.Id,
                Code = regionsDomain.Code,
                Name = regionsDomain.Name,
                RegionImageUrl = regionsDomain.RegionImageUrl
            };
           */
            
            //Return DTO to client  Using AutoMapper to map Domain Models to DTOs
            return Ok(mapper.Map<RegionDto>(regionsDomain));

        }

        //Post to Create New Region
        //POST  : https://localhost:7105/api/regions
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
         //   if (ModelState.IsValid) 
         //   {
                //Map DTO to Domain Model
                /* var regionDomainModel = new Region()
                 {
                     Code = addRegionRequestDto.Code,
                     Name = addRegionRequestDto.Name,
                     RegionImageUrl = addRegionRequestDto.RegionImageUrl
                 }; */
                var regionDomainModel = mapper.Map<Region>(addRegionRequestDto);
                //use domain model to create region in database

                regionDomainModel = await regionRepository.CreateAsync(regionDomainModel);

                //Map domain model back to DTO
                /* var regionDto = new RegionDto()
                 {
                     Id = regionDomainModel.Id,
                     Code = regionDomainModel.Code,
                     Name = regionDomainModel.Name,
                     RegionImageUrl = regionDomainModel.RegionImageUrl
                 }; */
                var regionDto = mapper.Map<RegionDto>(regionDomainModel);
                return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);
        //    }

        //    else 
        //    {
        //        return BadRequest(ModelState);
        //    }
                
        }

        //update region
        //PUT  : https://localhost:7105/api/regions/{id}

        [HttpPut]
        [Route("{id:guid}")]
        [ValidateModel]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Update([FromRoute] Guid id, UpdateRegionRequestDto updateRegionRequestDto)
        {
            
                //Map DTO to Domain Model
                /*
                var regionDomainModel = new Region()
                {
                    Code = updateRegionRequestDto.Code,
                    Name = updateRegionRequestDto.Name,
                    RegionImageUrl = updateRegionRequestDto.RegionImageUrl
                };
                */
                var regionDomainModel = mapper.Map<Region>(updateRegionRequestDto);
                //Check if region exists
                var existingRegion = await regionRepository.UpdateAsync(id, regionDomainModel);
                if (existingRegion == null)
                {
                    return NotFound();
                }

                //Map domain model back to DTO
                /*
                var regionDto = new RegionDto()
                {
                    Id = regionDomainModel.Id,
                    Code = regionDomainModel.Code,
                    Name = regionDomainModel.Name,
                    RegionImageUrl = regionDomainModel.RegionImageUrl
                }; 
                 */
                return Ok(mapper.Map<RegionDto>(existingRegion));

            
        }

        //Delete Region
        //DELETE : https://localhost:7105/api/regions/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> Delete([FromRoute] Guid id) 
        {
            //Check if region exists
            var regionDomainModel = await regionRepository.DeleteAsync(id);
            if (regionDomainModel == null)
            {
                return NotFound();
            }

            //return deleted region back to client
            //Map domain model back to DTO
            /*
            var regionDto = new RegionDto()
            {
                Id = regionDomai    nModel.Id,
                Code = regionDomainModel.Code,
                Name = regionDomainModel.Name,
                RegionImageUrl = regionDomainModel.RegionImageUrl
            };
            */
            return Ok(mapper.Map<RegionDto>(regionDomainModel));

        }
    }
}
