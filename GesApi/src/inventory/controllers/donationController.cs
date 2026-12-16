using gesApi.src.shared.utils.exceptions;
using GesApi.src.inventory.dtos.donation;
using GesApi.src.inventory.services.servicesInterface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GesApi.src.inventory.controllers {
    [ApiController]
    [Route("[controller]")]
    public class DonationController : ControllerBase {
        private readonly IDonationService _donationService;
        public DonationController(IDonationService donationService) {
            _donationService = donationService;
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateNewDonation([FromBody] DonationReq donation) {
            try {
                DonationRes res = await _donationService.CreateDonation(donation);
                return Created("", res);
            }
            catch (ValueOutOfRangeException voore) {
                return StatusCode(StatusCodes.Status400BadRequest, voore.Message);
            }
            catch (KeyNotFoundException knfe) {
                return StatusCode(StatusCodes.Status404NotFound, knfe.Message);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("")]
        public async Task<IActionResult> ReadAllDonations() {
            try {
                List<DonationRes> res = await _donationService.ReadAllDonations();
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> ReadDonationById([FromRoute] long id) {
            try {
                DonationRes res = await _donationService.ReadDonationById(id);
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