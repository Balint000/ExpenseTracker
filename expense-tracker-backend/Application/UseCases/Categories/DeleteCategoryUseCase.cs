using Application.Interfaces.Repository;
using Application.Interfaces.UseCases;
using Domain.Entities;

namespace Application.UseCases.Categories;

public class DeleteCategoryUseCase(ICategoryRepository repository): IDeleteCategoryUseCase
{
    public async Task ExecuteAsync(int id)
    {
        if (await repository.GetCategoryById(id) is null) throw new KeyNotFoundException("Category not found");

        await repository.Delete(id);
    }
}