using Application.Interfaces.Repository;
using Application.Interfaces.UseCases;
using Domain.Entities;

namespace Application.UseCases.Categories;

public class GetAllCategoriesUseCase(ICategoryRepository repository): IGetAllCategoriesUseCase
{
    public async Task<List<Category>> ExecuteAsync()
    {
        return await repository.GetAllCategories();;
    }
}