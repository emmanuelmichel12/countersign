using Countersign.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Countersign.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace Countersign.Api.Controllers;

public record CreateSiteRequest([Required, StringLength(120)] string Name);

[ApiController]
[Route("api/v1/sites")]
public class SitesController : ControllerBase
{
    private readonly SiteService _sites;

    public SitesController(SiteService site)
    {
        _sites = site;
    }

    [HttpGet]
    public async Task<ActionResult<List<Site>>> GetAll()
    {
        return Ok(await _sites.GetAllAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Site>> GetById(Guid id)
    {
        var found = await _sites.GetByIdAsync(id);
        return found is null ? NotFound() : Ok(found);
    }

    [HttpPost]
    public async Task<ActionResult<Site>> Create(CreateSiteRequest request)
    {
        var created = await _sites.CreateAsync(request.Name);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}