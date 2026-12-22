using Domain.Entities;

namespace Application.Interfaces.UseCases;

public interface IUpdateCategoryUseCase
{
    Task<Category> ExecuteAsync(int id, string name, string? description = null);
}