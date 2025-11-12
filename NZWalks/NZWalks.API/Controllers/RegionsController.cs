using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
    //https://localhost:1234/api/regions
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;

        public NZWalksDbContext DbContext { get; }

        public RegionsController(NZWalksDbContext dbContext,
            IRegionRepository regionRepository,
            IMapper mapper,
            ILogger<RegionsController> logger
            )
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        // GET ALL REGIONS
        // GET: https://localhost:PortNumber/api/regions
        [HttpGet]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> getAll()
        {
            var regionsDomain = await regionRepository.GetAllAsync();
            return Ok(regionsDomain);
        }


        // GET Region by id
        // GET: https://localhost:PortNumber/api/regions/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> getRowById([FromRoute] Guid id)
        {
            //var region = dbContext.Regions.Find(id);
            var regionDomain = await regionRepository.getRowByIdAsync(id);
            if (regionDomain == null)
            {
                return NotFound();
            }

            //var regionDto = new RegionDto()
            //{
            //    Code = regionDomain.Code,
            //    Name = regionDomain.Name,
            //    RegionImageUrl = regionDomain.RegionImageUrl
            //};
            var regionsDto = mapper.Map<RegionDto>(regionDomain);
            return Ok(regionsDto);
        }


        //POST Create Region row
        //POST: https://localhost:PortNumber/api/regions/
        [HttpPost]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> CreateNewRegion([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            //var regionDomainModel = new Region
            //{
            //    Code = addRegionRequestDto.Code,
            //    Name = addRegionRequestDto.Name,
            //    RegionImageUrl = addRegionRequestDto.RegionImageUrl
            //};


            var regionDomainModel = mapper.Map<Region>(addRegionRequestDto);

            await regionRepository.CreateNewRegionAsync(regionDomainModel);
            return CreatedAtAction(nameof(getRowById), new { id = regionDomainModel.Id }, regionDomainModel);

        }


        //PUT Update Region row
        //PUT: https://localhost:PortNumber/api/regions/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> UpdateRegionRow([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {
            //var RegionDomainModel = new Region { 
            //    Code = updateRegionRequestDto.Code,
            //    Name = updateRegionRequestDto.Name,
            //    RegionImageUrl= updateRegionRequestDto.RegionImageUrl
            //};
            var RegionDomainModel = mapper.Map<Region>(updateRegionRequestDto);

            RegionDomainModel = await regionRepository.UpdateRegionAsync(id, RegionDomainModel);
            if (RegionDomainModel == null)
            {
                return NotFound();
            }
            return Ok(new { Message = "Successful update", Region = RegionDomainModel });

        }


        //Delete Region row
        //DELETE: https://localhost:PortNumber/api/regions/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles = "Writer,Reader")]
        public async Task<IActionResult> DeleteRow([FromRoute] Guid id)
        {
            var regionDomainModal = await regionRepository.DeleteRowAsync(id);
            if (regionDomainModal == null)
            {
                return NotFound();
            }
            return Ok(regionDomainModal);
        }
    }
}
