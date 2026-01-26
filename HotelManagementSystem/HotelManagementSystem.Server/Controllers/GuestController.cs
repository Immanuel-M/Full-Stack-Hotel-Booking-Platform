// Author: Immanuel Morris
// CSE 5720 – Lab 3
// Date: Fall 2025

using HotelManagementSystem.Server.Models;
using HotelManagementSystem.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementSystem.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuestController : ControllerBase
    {
        private readonly IHotelService _service;

        public GuestController(IHotelService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<Guest>> GetGuests()
        {
            return await _service.GetGuestsAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Guest>> GetGuestById(int id)
        {
            var guest = await _service.GetGuestByIdAsync(id);

            if (guest == null)
                return NotFound();

            return guest;
        }

        [HttpPost]
        public async Task<IActionResult> AddGuest(Guest guest)
        {
            await _service.AddGuestAsync(guest);
            return Ok(new { message = "Guest added successfully" });
        }
    }
}

