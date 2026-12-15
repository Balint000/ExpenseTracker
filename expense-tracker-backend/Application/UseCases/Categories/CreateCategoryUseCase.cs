using Application.Interfaces.Repository;
using Domain.Entities;

namespace Application.UseCases.Categories;

public class CreateCategoryUseCase(ICategoryRepository repository)
{
    public async Task<Category> ExecuteAsync(string name, string? description = "")
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException(nameof(name));

        var category = new Category
        {
            Name = name, 
            Description = description ?? string.Empty
        };
        
        await repository.Create(category);
        
        return category;
    }
}