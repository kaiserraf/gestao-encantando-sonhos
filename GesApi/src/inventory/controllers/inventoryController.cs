using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace gesApi.src.inventory.controllers {
    [ApiController]
    [Route("[controller]")]
    public class inventoryController : ControllerBase {

        [HttpPost("")]
        public async Task<IActionResult> CreateNewProduct() {
            return null;
        }

        [HttpGet("")]
        public async Task<IActionResult> ListAllProducts() {
            return null;
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> ListProductById() {
            return null;
        }

        [HttpPost("{id:long}")]
        public async Task<IActionResult> UpdateQuantityById() {
            return null;
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteProductById() {
            return null;
        }
    }
}