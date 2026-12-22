namespace Application.Interfaces.UseCases;

public interface IDeleteCategoryUseCase
{
    Task ExecuteAsync(int id);
}