using AutoMapper;
using BookingApi.Application.DTO;
using BookingApi.Application.DTO.Resources;
using BookingApi.Domain.Entity;
using BookingApi.Domain.Exceptions;
using BookingApi.Domain.Filters;
using BookingApi.Domain.Interfaces;

namespace BookingApi.Application.Services.Resources;

public class ResourceService : IResourceService
{
    private readonly IResourceRepository _resourceRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public ResourceService(IResourceRepository resourceRepository, ICategoryRepository categoryRepository, IMapper mapper)
    {
        _resourceRepository = resourceRepository;
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<ResourceDto>> GetPagedAsync(ResourceFilter filter)
    {
        var (items, total) = await _resourceRepository.GetPagedAsync(filter);
        return new PagedResult<ResourceDto>
        {
            Items = _mapper.Map<List<ResourceDto>>(items),
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = total
        };
    }

    public async Task<ResourceDto> GetByIdAsync(Guid id)
    {
        return _mapper.Map<ResourceDto>(await FindAsync(id));
    }

    public async Task<ResourceDto> CreateAsync(ResourceRequest request)
    {
        await EnsureCategoryExistsAsync(request.CategoryId);
        var resource = new Resource
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Capacity = request.Capacity,
            IsActive = request.IsActive,
            CategoryId = request.CategoryId
        };
        await _resourceRepository.AddAsync(resource);
        await _resourceRepository.SaveChangesAsync();
        return _mapper.Map<ResourceDto>(await FindAsync(resource.Id));
    }

    public async Task<ResourceDto> UpdateAsync(Guid id, ResourceRequest request)
    {
        var resource = await FindAsync(id);
        await EnsureCategoryExistsAsync(request.CategoryId);
        resource.Name = request.Name.Trim();
        resource.Description = request.Description?.Trim();
        resource.Capacity = request.Capacity;
        resource.IsActive = request.IsActive;
        resource.CategoryId = request.CategoryId;
        await _resourceRepository.SaveChangesAsync();
        return _mapper.Map<ResourceDto>(await FindAsync(id));
    }

    public async Task DeleteAsync(Guid id)
    {
        var resource = await FindAsync(id);
        if (await _resourceRepository.HasBookingsAsync(id))
        {
            throw new ConflictException("Resource has bookings and cannot be deleted. Set IsActive=false instead.");
        }
        _resourceRepository.Remove(resource);
        await _resourceRepository.SaveChangesAsync();
    }

    private async Task<Resource> FindAsync(Guid id)
    {
        return await _resourceRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Resource {id} not found.");
    }

    private async Task EnsureCategoryExistsAsync(Guid categoryId)
    {
        if (await _categoryRepository.GetByIdAsync(categoryId) == null)
        {
            throw new NotFoundException($"Category {categoryId} not found.");
        }
    }
}
