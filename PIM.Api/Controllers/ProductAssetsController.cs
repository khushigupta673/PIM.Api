using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAssetsController : ControllerBase
    {
        private readonly IProductAssetRepository _repo;

        public ProductAssetsController(IProductAssetRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("{productId:int}")]
        public async Task<IActionResult> GetByProduct(int productId)
        {
            var items = await _repo.GetByProductIdAsync(productId);
            return Ok(items);
        }

        [HttpGet("{productId:int}/{assetId:int}")]
        public async Task<IActionResult> Get(int productId, int assetId)
        {
            var item = await _repo.GetAsync(productId, assetId);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        [Authorize(Policy = "EditorOrAdmin")]
        public async Task<IActionResult> Create(ProductAsset pa)
        {
            var ok = await _repo.CreateAsync(pa);
            return ok 
                ? CreatedAtAction(nameof(Get), new { productId = pa.ProductId, assetId = pa.AssetId }, pa) 
                : StatusCode(500, "Failed to assign asset to product");
        }

        [HttpPut]
        [Authorize(Policy = "EditorOrAdmin")]
        public async Task<IActionResult> Update(ProductAsset pa)
        {
            var ok = await _repo.UpdateAsync(pa);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{productId:int}/{assetId:int}")]
        [Authorize(Policy = "EditorOrAdmin")]
        public async Task<IActionResult> Delete(int productId, int assetId)
        {
            var ok = await _repo.DeleteAsync(productId, assetId);
            return ok ? NoContent() : NotFound();
        }
    }
}
