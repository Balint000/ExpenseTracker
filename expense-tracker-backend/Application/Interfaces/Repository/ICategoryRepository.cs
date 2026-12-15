using Domain.Entities;

namespace Application.Interfaces.Repository;

public interface ICategoryRepository
{
    Task<Category> GetCategoryById(int id);
    Task<Category> Create(Category category);
    Task<Category> Delete(int id);
}