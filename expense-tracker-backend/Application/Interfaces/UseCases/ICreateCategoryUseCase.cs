using Domain.Entities;

namespace Application.Interfaces.UseCases;

public interface ICreateCategoryUseCase
{
    Task<Category> ExecuteAsync(string name, string? description = null);
}