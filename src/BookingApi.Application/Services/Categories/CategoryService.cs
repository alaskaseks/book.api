using AutoMapper;
using BookingApi.Application.DTO;
using BookingApi.Application.DTO.Categories;
using BookingApi.Domain.Entity;
using BookingApi.Domain.Exceptions;
using BookingApi.Domain.Filters;
using BookingApi.Domain.Interfaces;

namespace BookingApi.Application.Services.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<CategoryDto>> GetPagedAsync(CategoryFilter filter)
    {
        var (items, total) = await _categoryRepository.GetPagedAsync(filter);
        return new PagedResult<CategoryDto>
        {
            Items = _mapper.Map<List<CategoryDto>>(items),
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = total
        };
    }

    public async Task<CategoryDto> GetByIdAsync(Guid id)
    {
        return _mapper.Map<CategoryDto>(await FindAsync(id));
    }

    public async Task<CategoryDto> CreateAsync(CategoryRequest request)
    {
        var name = request.Name.Trim();
        if (await _categoryRepository.NameExistsAsync(name))
        {
            throw new ConflictException("Category with this name already exists.");
        }
        var category = new ResourceCategory { Name = name };
        await _categoryRepository.AddAsync(category);
        await _categoryRepository.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, CategoryRequest request)
    {
        var category = await FindAsync(id);
        var name = request.Name.Trim();
        if (await _categoryRepository.NameExistsAsync(name, id))
        {
            throw new ConflictException("Category with this name already exists.");
        }
        category.Name = name;
        await _categoryRepository.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await FindAsync(id);
        if (await _categoryRepository.HasResourcesAsync(id))
        {
            throw new ConflictException("Category has resources and cannot be deleted.");
        }
        _categoryRepository.Remove(category);
        await _categoryRepository.SaveChangesAsync();
    }

    private async Task<ResourceCategory> FindAsync(Guid id)
    {
        return await _categoryRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Category {id} not found.");
    }
}
