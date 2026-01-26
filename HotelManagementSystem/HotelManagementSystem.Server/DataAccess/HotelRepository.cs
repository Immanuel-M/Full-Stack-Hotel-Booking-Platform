// Author: Immanuel Morris
// CSE 5720 – Lab 3
// Date: Fall 2025

using Dapper;
using HotelManagementSystem.Server.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace HotelManagementSystem.Server.DataAccess
{
    public class HotelRepository : IHotelRepository
    {
        private readonly string _connectionString;

        public HotelRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // ========================
        // HOTEL METHODS
        // ========================

        public async Task<IEnumerable<Hotel>> GetHotelsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Hotel>("SELECT * FROM Hotel;");
        }

        public async Task<Hotel?> GetHotelByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QuerySingleOrDefaultAsync<Hotel>(
                "SELECT * FROM Hotel WHERE HotelId = @Id",
                new { Id = id });
        }

        public async Task AddHotelAsync(Hotel hotel)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "INSERT INTO Hotel (Name, Address, ZipCode) VALUES (@Name, @Address, @ZipCode);",
                hotel);
        }

        // ========================
        // ROOM METHODS
        // ========================

        public async Task<IEnumerable<Room>> GetRoomsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Room>("SELECT * FROM Room;");
        }

        public async Task<Room?> GetRoomByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QuerySingleOrDefaultAsync<Room>(
                "SELECT * FROM Room WHERE RoomId = @Id",
                new { Id = id });
        }

        public async Task AddRoomAsync(Room room)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "INSERT INTO Room (HotelId, RoomNumber, Price) VALUES (@HotelId, @RoomNumber, @Price);",
                room);
        }

        // ========================
        // GUEST METHODS
        // ========================

        public async Task<IEnumerable<Guest>> GetGuestsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Guest>("SELECT * FROM Guest;");
        }

        public async Task<Guest?> GetGuestByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QuerySingleOrDefaultAsync<Guest>(
                "SELECT * FROM Guest WHERE GuestId = @Id",
                new { Id = id });
        }

        public async Task AddGuestAsync(Guest guest)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                "INSERT INTO Guest (FullName, Email) VALUES (@FullName, @Email);",
                guest);
        }

        // ========================
        // BOOKING METHODS
        // ========================

        public async Task<IEnumerable<Booking>> GetBookingsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Booking>("SELECT * FROM Booking;");
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QuerySingleOrDefaultAsync<Booking>(
                "SELECT * FROM Booking WHERE BookingId = @Id",
                new { Id = id });
        }

        public async Task AddBookingAsync(Booking booking)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.ExecuteAsync(
                @"INSERT INTO Booking 
                (HotelId, RoomId, GuestId, CheckInDate, CheckOutDate)
                VALUES (@HotelId, @RoomId, @GuestId, @CheckInDate, @CheckOutDate);",
                booking);
        }
    }
}

