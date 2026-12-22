using Domain.Entities;

namespace Application.Interfaces.UseCases;

public interface IGetCategoryUseCase
{
    Task<Category> ExecuteAsync(int id);
}