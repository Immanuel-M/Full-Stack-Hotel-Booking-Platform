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
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _service;

        public BookingController(IBookingService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<Booking>> GetBookings()
            => await _service.GetBookingsAsync();

        // GET api/booking/{hotelNo}/{guestNo}/{roomNo}
        [HttpGet("{hotelNo}/{guestNo}/{roomNo}")]
        public async Task<ActionResult<Booking>> GetBookingById(int hotelNo, int guestNo, int roomNo)
        {
            var booking = await _service.GetBookingByIdAsync(hotelNo, guestNo, roomNo);

            if (booking == null)
                return NotFound();

            return booking;
        }

        [HttpPost]
        public async Task<IActionResult> AddBooking(Booking booking)
        {
            await _service.AddBookingAsync(booking);
            return Ok(new { message = "Booking created successfully" });
        }
    }
}
