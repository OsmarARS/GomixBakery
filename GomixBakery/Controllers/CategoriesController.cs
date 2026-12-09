using GomixBakery.Application.Contracts;
using GomixBakery.Application.DTOs.Categories;
using Microsoft.AspNetCore.Mvc;

namespace GomixBakery.Controllers;

public class CategoriesController(ICategoryService categoryService) : WebApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<ReadCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadCategoryDto>>> GetAll()
    {
        var result = await categoryService.GetAllAsync();

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReadCategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadCategoryDto>> GetById(int id)
    {
        var result = await categoryService.GetByIdAsync(id);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }
    
    [HttpPost]
    [ProducesResponseType(typeof(ReadCategoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReadCategoryDto>> Create(CreateCategoryDto createDto)
    {
        var result = await categoryService.CreateAsync(createDto);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }
    
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ReadCategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadCategoryDto>> Update(int id, UpdateCategoryDto updateDto)
    {
        var result = await categoryService.UpdateAsync(id, updateDto);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }
    
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ReadCategoryDto), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadCategoryDto>> Delete(int id)
    {
        var result = await categoryService.DeleteAsync(id);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return NoContent();
    }
}