using HotelManagementSystem.Server.Models;

namespace HotelManagementSystem.Server.DataAccess
{
    public interface IBookingRepository
    {
        Task<IEnumerable<Booking>> GetBookingsAsync();
        Task<Booking?> GetBookingByIdAsync(int hotelNo, int guestNo, int roomNo);
        Task AddBookingAsync(Booking booking);
    }
}
