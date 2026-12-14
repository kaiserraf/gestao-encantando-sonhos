using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using gesApi.src.inventory.dtos.product;
using GesApi.src.inventory.dtos.product;
using GesApi.src.inventory.services.servicesInterface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gesApi.src.inventory.controllers {
    [ApiController]
    [Route("[controller]")]
    public class inventoryController : ControllerBase {
        private readonly IInventoryService _inventoryService;
        public inventoryController(IInventoryService inventoryService) {
            _inventoryService = inventoryService;
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateNewProduct([FromBody] productReq products) {
            try {
                productRes res = await _inventoryService.CreateNewProduct(products);
                return Created("", res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("")]
        public async Task<IActionResult> ListAllProducts() {
            try {
                List<productRes> res = await _inventoryService.ListAllProducts();
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> ListProductById([FromRoute] long id) {
            try {
                productRes res = await _inventoryService.ListProductById(id);
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
            catch (KeyNotFoundException knfe) {
                return StatusCode(StatusCodes.Status404NotFound, knfe.Message);
            }
        }

        [HttpPost("{id:long}")]
        public async Task<IActionResult> UpdateQuantityById([FromBody] ProductFilter product, [FromRoute] long id) {
            try {
                productRes res = await _inventoryService.UpdateProductById(id, product);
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
        public async Task<IActionResult> DeleteProductById([FromRoute] long id) {
            try {
                bool res = await _inventoryService.DeleteProductById(id);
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