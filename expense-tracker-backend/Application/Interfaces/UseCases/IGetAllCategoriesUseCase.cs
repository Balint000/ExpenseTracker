using Domain.Entities;

namespace Application.Interfaces.UseCases;

public interface IGetAllCategoriesUseCase
{
    Task<List<Category>> ExecuteAsync();
}