using AutoMapper;
using NZWalks.API.Models.Domains;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            //here we creating a mapping between region domain model with out dto
            //it work vice vers that is domain -> dto and dto -> domain with the help of reversemap

            CreateMap<Regions, ResponseRegionsDTO>().ReverseMap();

            CreateMap<Regions, RequestRegionDTO>().ReverseMap();

            CreateMap<Walks, ResponseWalksDTO>().ReverseMap();

            CreateMap<Walks, RequestWalksDTO>().ReverseMap();

            CreateMap<Difficulty , ResponseDifficultDTO>().ReverseMap();
        }
    }
}
