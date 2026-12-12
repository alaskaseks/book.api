using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookingApi.Application.DTO.Categories;
using BookingApi.Application.Services.Categories;
using BookingApi.Domain.Entity;
using BookingApi.Domain.Filters;

namespace BookingApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ApiControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories([FromQuery] CategoryFilter filter)
        {
            return Respond(StatusCodes.Status200OK, "Ok", await _categoryService.GetPagedAsync(filter));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCategory(Guid id)
        {
            return Respond(StatusCodes.Status200OK, "Ok", await _categoryService.GetByIdAsync(id));
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryRequest model)
        {
            return Respond(StatusCodes.Status201Created, "Created", await _categoryService.CreateAsync(model));
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] CategoryRequest model)
        {
            return Respond(StatusCodes.Status200OK, "Updated", await _categoryService.UpdateAsync(id, model));
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            await _categoryService.DeleteAsync(id);
            return Respond<object>(StatusCodes.Status200OK, "Deleted");
        }
    }
}
