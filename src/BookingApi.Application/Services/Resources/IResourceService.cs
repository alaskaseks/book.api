using BookingApi.Application.DTO;
using BookingApi.Application.DTO.Resources;
using BookingApi.Domain.Filters;

namespace BookingApi.Application.Services.Resources;

public interface IResourceService
{
    Task<PagedResult<ResourceDto>> GetPagedAsync(ResourceFilter filter);
    Task<ResourceDto> GetByIdAsync(Guid id);
    Task<ResourceDto> CreateAsync(ResourceRequest request);
    Task<ResourceDto> UpdateAsync(Guid id, ResourceRequest request);
    Task DeleteAsync(Guid id);
}
