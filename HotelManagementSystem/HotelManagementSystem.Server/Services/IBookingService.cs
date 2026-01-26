using HotelManagementSystem.Server.Models;

namespace HotelManagementSystem.Server.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<Booking>> GetBookingsAsync();
        Task<Booking?> GetBookingByIdAsync(int hotelNo, int guestNo, int roomNo);
        Task AddBookingAsync(Booking booking);
    }
}
