using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using ZHPromptVideo.Api.Models.DTOs.Get;
using ZHPromptVideo.Api.Models.DTOs.PostPut;
using ZHPromptVideo.Api.Services;

namespace ZHPromptVideo.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/fitas-vhs")]
public sealed class FitasVhsController(IFitasVhsService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<FitaVhsResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] string? search,
        [FromQuery] int limit = 50,
        [FromQuery] int offset = 0,
        CancellationToken cancellationToken = default
    )
    {
        if (limit is < 1 or > 200)
        {
            return BadRequest(new { error = "limit deve estar entre 1 e 200." });
        }

        if (offset < 0)
        {
            return BadRequest(new { error = "offset deve ser >= 0." });
        }

        var rows = await service.ListAsync(search, limit, offset, cancellationToken);
        return Ok(rows);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType<FitaVhsResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById([FromRoute] long id, CancellationToken cancellationToken)
    {
        var fita = await service.GetByIdAsync(id, cancellationToken);
        return fita is null ? NotFound() : Ok(fita);
    }

    [HttpGet("by-codigo/{codigoLocal}")]
    [ProducesResponseType<FitaVhsResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCodigoLocal([FromRoute] string codigoLocal, CancellationToken cancellationToken)
    {
        var fita = await service.GetByCodigoLocalAsync(codigoLocal, cancellationToken);
        return fita is null ? NotFound() : Ok(fita);
    }

    [HttpPost]
    [ProducesResponseType<FitaVhsResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] FitaVhsUpsertRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var created = await service.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Conflict(new { error = "codigo_local já existe." });
        }
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType<FitaVhsResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromRoute] long id, [FromBody] FitaVhsUpsertRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await service.UpdateAsync(id, request, cancellationToken);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Conflict(new { error = "codigo_local já existe." });
        }
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete([FromRoute] long id, CancellationToken cancellationToken)
    {
        var deleted = await service.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
