using Countersign.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Countersign.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace Countersign.Api.Controllers;

public record CreateAssetRequest(
    Guid SiteId,
    [Required, StringLength(100)] string SerialNumber,
    [Required, StringLength(120)] string Name,
    [Required, StringLength(50)] string Type);

[ApiController]
[Route("api/v1/assets")]
public class AssetsController : ControllerBase
{
    private readonly AssetService _assets;

    public AssetsController(AssetService assets)
    {
        _assets = assets;
    }

    [HttpPost]
    public async Task<ActionResult<Asset>> Create(CreateAssetRequest request)
    {
        var asset = await _assets.CreateAsync(request.SiteId, request.SerialNumber, request.Name, request.Type);
        if (asset == null)
        {
            return BadRequest("Invalid site ID.");
        }
        return CreatedAtAction(nameof(GetById), new { id = asset.Id }, asset);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Asset>> GetById(Guid id)
    {
        var asset = await _assets.GetByIdAsync(id);
        return asset == null ? NotFound() : Ok(asset);
    }

    [HttpGet]
    public async Task<ActionResult<List<Asset>>> GetAll()
    {
        return Ok(await _assets.GetAllAsync());
    }
}