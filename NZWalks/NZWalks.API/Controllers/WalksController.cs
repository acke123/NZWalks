using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    // https://localhost:PortNumber/api/walks
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        public IWalkRepository WalkRepository { get; }

        public WalksController(IMapper mapper, IWalkRepository walkRepository)
        {
            this.mapper = mapper;
            WalkRepository = walkRepository;
        }

        //POST Create walks row
        //POST: https://localhost:PortNumber/api/walks/
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> CreateAsync([FromBody] AddWalkRequestDto addWalkRequestDto)
        {

            //Map DTO to Domain Model
            var walkDomainModel = mapper.Map<Walk>(addWalkRequestDto);
            await WalkRepository.CreateAsync(walkDomainModel);

            var walkDto = mapper.Map<WalkDto>(walkDomainModel);
            return Ok(walkDto);

        }

        //GET get walks row
        //GET: https://localhost:PortNumber/api/walks?filterOn=Name&filterQuery=Track&sortBy=Name&IsAscending=true&pageNumber=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] string? filterOn,
            [FromQuery] string? filterQuery,
            [FromQuery] string? sortBy,
            [FromQuery] bool? isAscending,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 1000
            )
        {
            var WalksModelDomain = await WalkRepository.GetAllAsync(filterOn, filterQuery, sortBy, isAscending ?? true, pageNumber, pageSize);
            return Ok(mapper.Map<List<WalkDto>>(WalksModelDomain));
        }

        //GET get walk by id
        //GET: https://localhost:PortNumber/api/walks/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> GetByIdAsync([FromRoute] Guid id)
        {
            var WalksModelDomain = await WalkRepository.GetByIdAsync(id);
            if (WalksModelDomain == null)
            {
                return NotFound();
            }
            return Ok(mapper.Map<WalkDto>(WalksModelDomain));
        }

        //Update walks by ID
        //PUT: https://localhost:PortNumber/api/walks/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> UpdateAsync([FromRoute] Guid id, [FromBody] UpdateWalkRequestDto updateWalkRequestDto)
        {

            var walkDomainModel = mapper.Map<Walk>(updateWalkRequestDto);
            var walkUpdatedModel = await WalkRepository.UpdateAsync(id, walkDomainModel);
            if (walkUpdatedModel == null)
            {
                return NotFound();
            }

            var WalkDto = mapper.Map<WalkDto>(walkUpdatedModel);
            return Ok(WalkDto);

        }

        //Delete WalkBy ID
        //Delete: https://localhost:PortNumber/api/walks/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> DeleteAsync([FromRoute] Guid id)
        {
            var deletedRow = await WalkRepository.DeleteAsync(id);
            if (deletedRow == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<WalkDto>(deletedRow));
        }
    }
}
