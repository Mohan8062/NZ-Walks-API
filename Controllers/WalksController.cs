using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using NZWalks.API.Models.Domains;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IWalksRepository _walksRepository;
        private readonly IMapper _mapper;
        public WalksController(IWalksRepository walksRepository , IMapper mapper)
        {
            _walksRepository = walksRepository;
            _mapper = mapper;
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RequestWalksDTO requestwalksDTO)
        {
            if (ModelState.IsValid)
            {
                //map the DTO with Domain
                var walkdomains = _mapper.Map<Walks>(requestwalksDTO);

                //add the data into db
                walkdomains = await _walksRepository.createAsync(walkdomains);

                //map the domain into dto 
                var walksdto = _mapper.Map<ResponseWalksDTO>(walkdomains);

                return CreatedAtAction(nameof(GetById), new { id = walksdto.Id }, walksdto);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet]
        //GET: /api/walks?filterOn=Name&filterQuery=Track       

        public async Task<IActionResult> GetAll([FromQuery] string? filteron , [FromQuery] string? filterQuery , 
            [FromQuery] string? sortby ,[FromQuery] bool? isAscending , 
            [FromQuery] int PageNo = 1 ,[FromQuery] int PageSize = 1000)
        {
            //getting data from db
            var walksdomain = await _walksRepository.GetAllAsync(filteron , filterQuery , 
                sortby , isAscending ?? true , PageNo , PageSize);


            //mapping the domain model with dto
            var walksdto = _mapper.Map<List<ResponseWalksDTO>>(walksdomain);

            return Ok(walksdto);
        }


        [HttpGet("{id:guid}")]

        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //get the data from DB
            var walksdomain = await _walksRepository.GetByIdAsync(id);

            if(walksdomain == null)
            {
                return NotFound();
            }

            //map the domain model with dto

            var walksdto = _mapper.Map<ResponseWalksDTO>(walksdomain);

            return Ok(walksdto);
        }


        [HttpPut("{id:guid}")]

        public async Task<IActionResult> Update(Guid id , RequestWalksDTO requestWalksDTO)
        {
            if (ModelState.IsValid)
            {

                //map the dto with domainmodel

                var walksdomain = _mapper.Map<Walks>(requestWalksDTO);

                walksdomain = await _walksRepository.UpdateAsync(id, walksdomain);

                if (walksdomain == null)
                {
                    return NotFound();
                }

                //map the dto with domain

                var walksdto = _mapper.Map<ResponseWalksDTO>(walksdomain);

                return Ok(walksdto);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpDelete("{id:guid}")]

        public async Task<IActionResult> Delete(Guid id)
        {
            var walkdomain = await _walksRepository.DeleteAsync(id);

            if(walkdomain == null)
            {
                return NotFound();
            }

            //map domain model with dto
            var walksdto = _mapper.Map<ResponseWalksDTO>(walkdomain);

            return Ok(walksdto);
        }

    }
}
