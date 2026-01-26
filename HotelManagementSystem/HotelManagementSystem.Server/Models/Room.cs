//Author: Immanuel Morris
//CSE 5720 - Lab 3
//Date: Fall 2025
namespace HotelManagementSystem.Server.Models
{
    public class Room
    {
        public int RoomId { get; set; }
        public int HotelId { get; set; }
        public string RoomNumber { get; set; } = "";
        public string RoomType { get; set; } = "";
        public decimal PricePerNight { get; set; }

        // Navigation
        public Hotel? Hotel { get; set; }
    }
}
