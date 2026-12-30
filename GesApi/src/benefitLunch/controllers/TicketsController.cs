using gesApi.src.shared.dtos.user;
using gesApi.src.benefitLunch.dtos.ticket;
using gesApi.src.shared.services.servicesInterface;
using gesApi.src.benefitLunch.services.servicesInterface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using gesApi.src.shared.utils.exceptions;

namespace gesApi.src.benefitLunch.controllers {
    [ApiController]
    [Route("[controller]")]
    // [Authorize]
    public class TicketsController : ControllerBase {
        private readonly ITicketService _ticketService;
        public TicketsController(ITicketService ticketService) {
            _ticketService = ticketService;
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateNewTicket([FromBody] TicketReq ticket) {
            try {
                TicketRes res = await _ticketService.CreateTicket(ticket);
                return Created("", res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpPost("create/batch")]
        public async Task<IActionResult> CreateNewTicketsBatch([FromBody] List<TicketReq> tickets) {
            if (tickets is null || tickets.Count == 0) {
                return StatusCode(
                    StatusCodes.Status400BadRequest,
                    "A lista de ingressos não pode estar vazia."
                );
            }

            try {
                List<TicketRes> res = await _ticketService.CreateTicketsBatch(tickets);
                return Created("", res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("")]
        public async Task<IActionResult> ReadAllTickets() {
            try {
                List<TicketRes> res = await _ticketService.ReadAllTickets();
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> ReadTicketById([FromRoute] long id) {
            try {
                TicketRes res = await _ticketService.ReadTicketById(id);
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
        public async Task<IActionResult> ReadTicketsByFilter([FromQuery] TicketFilters ticket) {
            try {
                List<TicketRes> res = await _ticketService.ReadTicketsByFilter(ticket);
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
        }

        [HttpPost("{id:long}")]
        public async Task<IActionResult> ClearedTicketById([FromRoute] long id) {
            try {
                TicketRes res = await _ticketService.ClearedTicketById(id);
                return Ok(res);
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
            catch (KeyNotFoundException knfe) {
                return StatusCode(StatusCodes.Status404NotFound, knfe.Message);
            }
            catch (ClearedException ce) {
                return StatusCode(StatusCodes.Status400BadRequest, ce.Message);
            }
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteTicket([FromRoute] long id) {
            try {
                bool res = await _ticketService.DeleteTicket(id);
                return Ok("DELETED");
            }
            catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
                return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
            }
            catch (KeyNotFoundException knfe) {
                return StatusCode(StatusCodes.Status404NotFound, knfe.Message);
            }
        }

        [HttpPost("cleared/batch/{id:long}")]
        public async Task<IActionResult> ClearedTicketsByBuyer([FromRoute] long id) {
            try {
                List<TicketRes> res = await _ticketService.ClearedTicketsByBuyer(id);
                return Ok(res);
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