using gesApi.src.benefitLunch.dtos.buyer;
using gesApi.src.shared.dtos.employee;
using gesApi.src.shared.services.servicesInterface;
using gesApi.src.benefitLunch.services.servicesInterface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gesApi.src.benefitLunch.controllers {

    [ApiController]
    [Route("[controller]")]
    // [Authorize]
    public class BuyersController : ControllerBase {
        private readonly IBuyerService _buyerService;
        public BuyersController(IBuyerService buyerService) {
            _buyerService = buyerService;
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateNewBuyer([FromBody] BuyerReqRes ticket) {
            try {
                BuyerReqRes res = await _buyerService.CreateBuyer(ticket);
                return Created("", res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpPost("batch")]
        public async Task<IActionResult> CreateNewBuyersBatch([FromBody] List<BuyerReqRes> buyers) {
            if(buyers.Count == 0 || buyers is null) {
                return StatusCode(
                    StatusCodes.Status400BadRequest,
                    "A lista de Compradores não pode estar vazia."
                );
            }

            try {
                List<BuyerReqRes> res = await _buyerService.CreateBuyersBatch(buyers);
                return Created("", res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("")]
        public async Task<IActionResult> ReadAllBuyers() {
            try {
                List<BuyerReqRes> res = await _buyerService.ReadAllBuyers();
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> ReadBuyerById([FromRoute] long id) {
            try {
                BuyerReqRes res = await _buyerService.ReadBuyerById(id);
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
            catch (KeyNotFoundException knfe) {
                return StatusCode(StatusCodes.Status404NotFound, knfe.Message);
            }
        }

        [HttpGet("Filter")]
        public async Task<IActionResult> ReadBuyersByFilter([FromQuery] BuyerFilter buyer) {
            try {
                List<BuyerReqRes> res = await _buyerService.ReadBuyersByFilter(buyer);
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpPost("{id:long}")]
        public async Task<IActionResult> UpdateBuyerById([FromRoute] long id, [FromBody] BuyerFilter buyer) {
            try {
                BuyerReqRes res = await _buyerService.UpdateBuyerById(buyer, id);
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
            catch (KeyNotFoundException knfe) {
                return StatusCode(StatusCodes.Status404NotFound, knfe.Message);
            }
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteBuyerById([FromRoute] long id) {
            try {
                bool res = await _buyerService.DeleteBuyerById(id);
                return Ok("DELETED");
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
            catch (KeyNotFoundException knfe) {
                return StatusCode(StatusCodes.Status404NotFound, knfe.Message);
            }
        }
    }
}