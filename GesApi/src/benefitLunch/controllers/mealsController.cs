using gesApi.src.benefitLunch.dtos.meal;
using gesApi.src.shared.services.servicesInterface;
using gesApi.src.benefitLunch.services.servicesInterface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gesApi.src.benefitLunch.controllers {
    [ApiController]
    [Route("[controller]")]
    public class MealsController : ControllerBase {
        private readonly IMealService _mealService;

        public MealsController(IMealService mealService) {
            _mealService = mealService;
        }

        [HttpGet("")]
        public async Task<IActionResult> ReadAllMeals() {
            try {
                List<MealRes> res = await _mealService.ReadAllMeals();
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ReadMealById([FromRoute] int id) {
            try {
                MealRes res = await _mealService.ReadMealById(id);
                return Ok(res);
            }
            catch (KeyNotFoundException knfe) {
                return StatusCode(StatusCodes.Status404NotFound, knfe.Message);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }
    }
}
