using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookingApi.Application.DTO.Resources;
using BookingApi.Application.Services.Resources;
using BookingApi.Domain.Entity;
using BookingApi.Domain.Filters;

namespace BookingApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourcesController : ApiControllerBase
    {
        private readonly IResourceService _resourceService;

        public ResourcesController(IResourceService resourceService)
        {
            _resourceService = resourceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetResources([FromQuery] ResourceFilter filter)
        {
            return Respond(StatusCodes.Status200OK, "Ok", await _resourceService.GetPagedAsync(filter));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetResource(Guid id)
        {
            return Respond(StatusCodes.Status200OK, "Ok", await _resourceService.GetByIdAsync(id));
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]
        public async Task<IActionResult> CreateResource([FromBody] ResourceRequest model)
        {
            return Respond(StatusCodes.Status201Created, "Created", await _resourceService.CreateAsync(model));
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateResource(Guid id, [FromBody] ResourceRequest model)
        {
            return Respond(StatusCodes.Status200OK, "Updated", await _resourceService.UpdateAsync(id, model));
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteResource(Guid id)
        {
            await _resourceService.DeleteAsync(id);
            return Respond<object>(StatusCodes.Status200OK, "Deleted");
        }
    }
}
