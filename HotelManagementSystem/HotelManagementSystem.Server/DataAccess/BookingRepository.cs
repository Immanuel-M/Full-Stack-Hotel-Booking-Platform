// Author: Immanuel Morris
// CSE 5720 – Lab 3
// Date: Fall 2025

using System.Data.SqlClient;
using Dapper;
using HotelManagementSystem.Server.Models;
using Microsoft.Extensions.Configuration;

namespace HotelManagementSystem.Server.DataAccess
{
    public class BookingRepository : IBookingRepository
    {
        private readonly string _connectionString;

        public BookingRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Booking>> GetBookingsAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                SELECT hotelNo, guestNo, roomNo, dateFrom, dateTo
                FROM Booking";

            return await connection.QueryAsync<Booking>(sql);
        }

        public async Task<Booking?> GetBookingByIdAsync(int hotelNo, int guestNo, int roomNo)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                SELECT hotelNo, guestNo, roomNo, dateFrom, dateTo
                FROM Booking
                WHERE hotelNo = @hotelNo AND guestNo = @guestNo AND roomNo = @roomNo";

            return await connection.QuerySingleOrDefaultAsync<Booking>(sql,
                new { hotelNo, guestNo, roomNo });
        }

        public async Task AddBookingAsync(Booking booking)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                INSERT INTO Booking (hotelNo, guestNo, roomNo, dateFrom, dateTo)
                VALUES (@HotelNo, @GuestNo, @RoomNo, @DateFrom, @DateTo)";

            await connection.ExecuteAsync(sql, booking);
        }
    }
}
