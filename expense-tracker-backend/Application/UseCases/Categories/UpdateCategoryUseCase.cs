using Application.Interfaces.Repository;
using Application.Interfaces.UseCases;
using Domain.Entities;

namespace Application.UseCases.Categories;

public class UpdateCategoryUseCase(ICategoryRepository repository): IUpdateCategoryUseCase
{
    public async Task<Category> ExecuteAsync(int id, string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(nameof(name));

        var category = await repository.GetCategoryById(id);
        if (category is null) throw new KeyNotFoundException("Category not found");

        category.Name = name;
        category.Description = description ?? category.Description;
        category.UpdatedAt =  DateTime.UtcNow;
        
        await repository.Update(category);
        
        return category;
    }
}