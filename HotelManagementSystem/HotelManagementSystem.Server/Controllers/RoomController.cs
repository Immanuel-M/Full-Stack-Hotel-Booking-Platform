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
    public class RoomController : ControllerBase
    {
        private readonly IHotelService _service;

        public RoomController(IHotelService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<Room>> GetRooms()
        {
            return await _service.GetRoomsAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Room>> GetRoomById(int id)
        {
            var room = await _service.GetRoomByIdAsync(id);

            if (room == null)
                return NotFound();

            return room;
        }

        [HttpPost]
        public async Task<IActionResult> AddRoom(Room room)
        {
            await _service.AddRoomAsync(room);
            return Ok(new { message = "Room added successfully" });
        }
    }
}

