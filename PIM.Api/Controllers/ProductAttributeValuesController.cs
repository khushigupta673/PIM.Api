using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PIM.Api.Interfaces;
using PIM.Api.Models;

namespace PIM.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAttributeValuesController : ControllerBase
    {
        private readonly IProductAttributeValueRepository _repo;

        public ProductAttributeValuesController(IProductAttributeValueRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("{productId:int}")]
        public async Task<IActionResult> GetByProduct(int productId)
        {
            var items = await _repo.GetByProductIdAsync(productId);
            return Ok(items);
        }

        [HttpPost]
        [Authorize(Policy = "EditorOrAdmin")]
        public async Task<IActionResult> Upsert(ProductAttributeValue pav)
        {
            var ok = await _repo.UpsertAsync(pav);
            return ok ? Ok() : StatusCode(500, "Failed to upsert attribute value");
        }

        [HttpPost("bulk/{productId:int}")]
        [Authorize(Policy = "EditorOrAdmin")]
        public async Task<IActionResult> UpsertBulk(int productId, IEnumerable<ProductAttributeValue> values)
        {
            var ok = await _repo.UpsertBulkAsync(productId, values);
            return ok ? Ok() : StatusCode(500, "Failed to bulk upsert attribute values");
        }

        [HttpDelete("{productId:int}/{attributeId:int}")]
        [Authorize(Policy = "EditorOrAdmin")]
        public async Task<IActionResult> Delete(int productId, int attributeId)
        {
            var ok = await _repo.DeleteAsync(productId, attributeId);
            return ok ? NoContent() : NotFound();
        }
    }
}
