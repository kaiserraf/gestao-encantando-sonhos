using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using gesApi.src.shared.data.modelsEFCore;
using GesApi.src.inventory.services.servicesInterface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gesApi.src.inventory.controllers {
    [ApiController]
    [Route("[controller]")]
    public class CategoriesController : ControllerBase {
        private readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService) {
            _categoryService = categoryService;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAllCategories() {
            try {
                List<Categories> res = await _categoryService.ListAllCategoriesService();
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}