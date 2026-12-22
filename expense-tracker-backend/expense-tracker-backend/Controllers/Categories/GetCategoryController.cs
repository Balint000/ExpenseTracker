using Application.Interfaces.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace expense_tracker_backend.Controllers.Categories;

[ApiController]
[Route("api/categories")]
public class GetCategoryController(IGetCategoryUseCase  useCase): ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var category = await useCase.ExecuteAsync(id);
        return Ok(category);         
    }
}