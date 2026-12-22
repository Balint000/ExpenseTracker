using Application.Interfaces.Repository;
using Application.Interfaces.UseCases;
using Domain.Entities;

namespace Application.UseCases.Categories;

public class GetCategoryUseCase(ICategoryRepository repository): IGetCategoryUseCase
{
    public async Task<Category> ExecuteAsync(int id)
    {
        var category = await repository.GetCategoryById(id);
        if (category is null) throw new KeyNotFoundException("Category not found");
        
        return category;
    }
}