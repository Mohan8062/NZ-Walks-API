using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domains;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDBContext _context; //DI for DB context
        private readonly IRegionRepository _regionRepository; //DI for Repo
        private readonly IMapper _mapper; //DI for Automapper
        public RegionsController(NZWalksDBContext context, IRegionRepository regionRepository, IMapper mapper)
        {
            _context = context;
            _regionRepository = regionRepository;
            _mapper = mapper;
        }


        //Note we are using DTO concepts to build a API in a secure way
        //we are using to dto class file ->
        //ResponseRegionsdto class  is to give data to the client
        //RequestRegionsdto class is used to get data from the client
        //Note im using Repository patterns to build this API
        //so all Db logic will be handle by Repository and HTTP request and response will be handle by Controller


        //GET all Elements without DTO
        [HttpGet("WithoutDTO")]
        public async Task<IActionResult> GetAllWithoutDTO()
        {
            var result = await _regionRepository.GetallAsync();
            return Ok(result);
        }



        //GET all Elements With DTO
        [Authorize]
        [HttpGet("WithDTO")]
        public async Task<IActionResult> GetWithtDTO([FromQuery] string? filteron , [FromQuery] string? filterquery,
            [FromQuery] string? sortby , bool? IsAscending , int PageNo = 1 , int PageSize = 1000 )
        {
            //get data from db 
            var regiondomain = await _regionRepository.GetallAsync(filteron , filterquery , 
                sortby , IsAscending ?? true , PageNo = 1 , PageSize = 1000);

            //map domain model with dto

            //var regiondto = new List<GETRegionsDTO>();  

            //foreach (var regiondata in regiondomain)
            //{
            //    regiondto.Add(new GETRegionsDTO()
            //    {
            //        Id = regiondata.Id,
            //        Code=regiondata.Code,
            //        Name = regiondata.Name,
            //        RegionImageUrl = regiondata.RegionImageUrl,
            //    });
            //}

            //map domain model with dto

            var regiondto = _mapper.Map<List<ResponseRegionsDTO>>(regiondomain);

            //returning dto to the frontend
            return Ok(regiondto);
        }


        //Get element by Id
        [Authorize(Roles = "Admin")]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //get data from db
            var regiondomain = await _regionRepository.GetByIdAsync(id);

            if (regiondomain == null)
            {
                return NotFound();
            }

            //map domain model with dto
            //var regiondto = new GETRegionsDTO
            //{
            //    Id=regiondomain.Id,
            //    Code=regiondomain.Code,
            //    Name=regiondomain.Name,
            //    RegionImageUrl=regiondomain.RegionImageUrl
            //};

            var regiondto = _mapper.Map<ResponseRegionsDTO>(regiondomain);

            return Ok(regiondto);

        }


        //Post
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RequestRegionDTO requestRegionDTO)
        {
            if (ModelState.IsValid)
            {
                //map the dto with domain
                //var domainregion = new Regions
                //{
                //    Code = postRegionDTO.Code,
                //    Name = postRegionDTO.Name,
                //    RegionImageUrl = postRegionDTO.RegionImageUrl
                //};

                var domainregion = _mapper.Map<Regions>(requestRegionDTO);

                domainregion = await _regionRepository.CreateAsync(domainregion);

                //again map the domain to dto
                //var regiondto = new GETRegionsDTO
                //{
                //    Id = domainregion.Id,
                //    Code=domainregion.Code,
                //    Name=domainregion.Name,
                //    RegionImageUrl = domainregion.RegionImageUrl,
                //};

                var regiondto = _mapper.Map<ResponseRegionsDTO>(domainregion);

                return CreatedAtAction(nameof(GetById), new { id = regiondto.Id }, regiondto);

                //return Created("", regiondto);


                //return Ok("Creation Done");
            }
            else
            {
                return BadRequest(ModelState);
            }

        }


        //Put
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] RequestRegionDTO requestRegionDTO)
        {
            if (ModelState.IsValid)
            {
                //map the DTO with domainmodel
                //var domainregion = new Regions
                //{
                //    Code = postregion.Code,
                //    Name = postregion.Name,
                //    RegionImageUrl = postregion.RegionImageUrl
                //};
                var domainregion = _mapper.Map<Regions>(requestRegionDTO);

                domainregion = await _regionRepository.UpdateAsync(id, domainregion);


                if (domainregion == null)
                {
                    return NotFound("The Id was invalid , so please enter the valid Id");
                }

                //now we want to show the changes back to the client
                //so we are going to map the domain model with the dto

                //var regiondto = new GETRegionsDTO
                //{
                //    Id = domainregion.Id,
                //    Code = domainregion.Code,
                //    Name = domainregion.Name,
                //    RegionImageUrl = domainregion.RegionImageUrl,
                //};

                var regiondto = _mapper.Map<ResponseRegionsDTO>(domainregion);

                return Ok(regiondto);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        //Delete
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            // the deleteasync method return a null value if the id was found in db
            //else it will delete the id in db and return the value back so that we can send it back to the user
            var domainregion = await _regionRepository.DeleteAsync(id);

            if (domainregion == null)
            {
                return NotFound("The Id was invalid , so please enter the valid Id");
            }

            //WE are going to send the deleted id detail to the client
            //so we are going to map the domain model -> dto

            //var regiondto = new GETRegionsDTO
            //{
            //    Id = domainregion.Id,
            //    Code = domainregion.Code,
            //    Name = domainregion.Name,
            //    RegionImageUrl = domainregion.RegionImageUrl
            //};

            var regiondto = _mapper.Map<ResponseRegionsDTO>(domainregion);

            return Ok(regiondto);

        }


    }
}
