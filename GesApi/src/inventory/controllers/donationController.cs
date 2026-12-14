using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace GesApi.src.inventory.controllers {
    [ApiController]
    [Route("[controller]")]
    public class donationController : ControllerBase {
        [HttpPost("")]
        public async Task<IActionResult> CreateNewDonation() {
            return null;
        }

        [HttpGet("")]
        public async Task<IActionResult> ReadAllDonations() {
            return null;            
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> ReadDonationById() {
            return null;
        }
    }
}