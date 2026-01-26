using HotelManagementSystem.Server.DataAccess;
using HotelManagementSystem.Server.Models;

namespace HotelManagementSystem.Server.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repo;

        public BookingService(IBookingRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<Booking>> GetBookingsAsync() => _repo.GetBookingsAsync();

        public Task<Booking?> GetBookingByIdAsync(int hotelNo, int guestNo, int roomNo)
            => _repo.GetBookingByIdAsync(hotelNo, guestNo, roomNo);

        public Task AddBookingAsync(Booking booking)
            => _repo.AddBookingAsync(booking);
    }
}
