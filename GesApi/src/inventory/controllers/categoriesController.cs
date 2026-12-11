using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace gesApi.src.inventory.controllers {
    [ApiController]
    [Route("[controller]")]
    public class categoriesController : ControllerBase {
        [HttpGet("")]
        public async Task<IActionResult> GetAllCategories() {
            return null;
        }
    }
}