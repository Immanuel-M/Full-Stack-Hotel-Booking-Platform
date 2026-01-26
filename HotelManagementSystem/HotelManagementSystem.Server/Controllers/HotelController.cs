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
    public class HotelController : ControllerBase
    {
        private readonly IHotelService _service;

        public HotelController(IHotelService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<Hotel>> GetHotels()
        {
            return await _service.GetHotelsAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Hotel>> GetHotelById(int id)
        {
            var hotel = await _service.GetHotelByIdAsync(id);

            if (hotel == null)
                return NotFound();

            return hotel;
        }

        [HttpPost]
        public async Task<IActionResult> AddHotel(Hotel hotel)
        {
            await _service.AddHotelAsync(hotel);
            return Ok(new { message = "Hotel added successfully" });
        }
    }
}
