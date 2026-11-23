using AutoMapper;

namespace Shravan.API.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Models.Domain.Region, Models.DTO.RegionDto>().ReverseMap(); 
            CreateMap<Models.DTO.AddRegionRequestDto, Models.Domain.Region>().ReverseMap();
            CreateMap<Models.DTO.UpdateRegionRequestDto, Models.Domain.Region>().ReverseMap();
            CreateMap<Models.DTO.AddWalkRequestDto, Models.Domain.Walk>().ReverseMap();  
            CreateMap<Models.Domain.Walk, Models.DTO.WalkDto>().ReverseMap();
            CreateMap<Models.Domain.Difficulty, Models.DTO.DifficultyDto>().ReverseMap();
            CreateMap<Models.DTO.UpdateWalkRequestDto, Models.Domain.Walk>().ReverseMap();
        }
    }
}
