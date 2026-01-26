//Author: Immanuel Morris
//CSE 5720 - Lab 3
//Date: Fall 2025
using System.Collections.Generic;
using System.Threading.Tasks;
using HotelManagementSystem.Server.Models;

namespace HotelManagementSystem.Server.DataAccess
{
    public interface IHotelRepository
    {
        // Hotel Methods
        Task<IEnumerable<Hotel>> GetHotelsAsync();
        Task<Hotel?> GetHotelByIdAsync(int id);
        Task AddHotelAsync(Hotel hotel);

        // Room Methods
        Task<IEnumerable<Room>> GetRoomsAsync();
        Task<Room?> GetRoomByIdAsync(int id);
        Task AddRoomAsync(Room room);

        // Guest Methods
        Task<IEnumerable<Guest>> GetGuestsAsync();
        Task<Guest?> GetGuestByIdAsync(int id);
        Task AddGuestAsync(Guest guest);

        // Booking Methods
        Task<IEnumerable<Booking>> GetBookingsAsync();
        Task<Booking?> GetBookingByIdAsync(int id);
        Task AddBookingAsync(Booking booking);
    }
}
