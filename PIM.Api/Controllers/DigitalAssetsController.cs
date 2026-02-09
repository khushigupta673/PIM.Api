using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DigitalAssetsController : ControllerBase
    {
        private readonly IDigitalAssetRepository _repo;
        public DigitalAssetsController(IDigitalAssetRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        [Authorize(Policy = "EditorOrAdmin")]
        public async Task<IActionResult> Create(DigitalAsset asset)
        {
            var id = await _repo.CreateAsync(asset);
            return CreatedAtAction(nameof(Get), new { id }, new { AssetId = id });
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "EditorOrAdmin")]
        public async Task<IActionResult> Update(int id, DigitalAsset asset)
        {
            if (id != asset.AssetId) return BadRequest("ID mismatch");
            
            var ok = await _repo.UpdateAsync(asset);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _repo.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}
