using BookingApi.Application.DTO;
using BookingApi.Application.DTO.Categories;
using BookingApi.Domain.Filters;

namespace BookingApi.Application.Services.Categories;

public interface ICategoryService
{
    Task<PagedResult<CategoryDto>> GetPagedAsync(CategoryFilter filter);
    Task<CategoryDto> GetByIdAsync(Guid id);
    Task<CategoryDto> CreateAsync(CategoryRequest request);
    Task<CategoryDto> UpdateAsync(Guid id, CategoryRequest request);
    Task DeleteAsync(Guid id);
}
