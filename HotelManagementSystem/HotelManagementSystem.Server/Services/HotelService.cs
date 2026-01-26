// Author: Immanuel Morris
// CSE 5720 – Lab 3
// Date: Fall 2025

using System.Collections.Generic;
using System.Threading.Tasks;
using HotelManagementSystem.Server.DataAccess;
using HotelManagementSystem.Server.Models;

namespace HotelManagementSystem.Server.Services
{
    public class HotelService : IHotelService
    {
        private readonly IHotelRepository _repository;

        public HotelService(IHotelRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<Hotel>> GetHotelsAsync() => _repository.GetHotelsAsync();
        public Task<Hotel?> GetHotelByIdAsync(int id) => _repository.GetHotelByIdAsync(id);
        public Task AddHotelAsync(Hotel hotel) => _repository.AddHotelAsync(hotel);

        public Task<IEnumerable<Room>> GetRoomsAsync() => _repository.GetRoomsAsync();
        public Task<Room?> GetRoomByIdAsync(int id) => _repository.GetRoomByIdAsync(id);
        public Task AddRoomAsync(Room room) => _repository.AddRoomAsync(room);

        public Task<IEnumerable<Guest>> GetGuestsAsync() => _repository.GetGuestsAsync();
        public Task<Guest?> GetGuestByIdAsync(int id) => _repository.GetGuestByIdAsync(id);
        public Task AddGuestAsync(Guest guest) => _repository.AddGuestAsync(guest);

        public Task<IEnumerable<Booking>> GetBookingsAsync() => _repository.GetBookingsAsync();
        public Task<Booking?> GetBookingByIdAsync(int id) => _repository.GetBookingByIdAsync(id);
        public Task AddBookingAsync(Booking booking) => _repository.AddBookingAsync(booking);
    }
}
