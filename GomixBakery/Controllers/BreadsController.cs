using GomixBakery.Application.Contracts;
using GomixBakery.Application.DTOs.Breads;
using Microsoft.AspNetCore.Mvc;

namespace GomixBakery.Controllers;

public class BreadsController(IBreadService breadService) : WebApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<ReadBreadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadBreadDto>>> GetAll()
    {
        var result = await breadService.GetAllAsync();

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReadBreadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadBreadDto>> GetById(int id)
    {
        var result = await breadService.GetByIdAsync(id);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ReadBreadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReadBreadDto>> Create(CreateBreadDto createDto)
    {
        var result = await breadService.CreateAsync(createDto);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ReadBreadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadBreadDto>> Update(int id, UpdateBreadDto updateDto)
    {
        var result = await breadService.UpdateAsync(id, updateDto);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await breadService.DeleteAsync(id);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return NoContent();
    }

    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Modify(int id)
    {
        var result = await breadService.ModifyStatusAsync(id);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return NoContent();
    }
}