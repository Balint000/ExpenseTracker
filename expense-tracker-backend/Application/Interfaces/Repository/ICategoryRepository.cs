using Domain.Entities;

namespace Application.Interfaces.Repository;

public interface ICategoryRepository
{
    Task<Category> GetCategoryById(int id);
    Task<List<Category>> GetAllCategories();
    Task<Category> Create(Category category);
    Task<Category> Update(Category  category);
    Task<Category> Delete(int id);
}