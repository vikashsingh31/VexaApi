using MediatR;
using Microsoft.AspNetCore.Mvc;
using VexaApi.Application.DTOs;
using VexaApi.Application.Features.Categories;

namespace VexaApi.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CategoriesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll(CancellationToken ct)
    {
        var result = await sender.Send(new GetAllCategoriesQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
    {
        var result = await sender.Send(new GetCategoryByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryRequest request, CancellationToken ct)
    {
        var created = await sender.Send(
            new CreateCategoryCommand(request.CategoryName, request.Description, request.IsActive), ct);

        return CreatedAtAction(nameof(GetById), new { id = created.CategoryId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryRequest request, CancellationToken ct)
    {
        var updated = await sender.Send(
            new UpdateCategoryCommand(id, request.CategoryName, request.Description, request.IsActive), ct);

        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await sender.Send(new DeleteCategoryCommand(id), ct);
        return deleted ? NoContent() : NotFound();
    }
}