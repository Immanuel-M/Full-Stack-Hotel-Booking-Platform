//Author: Immanuel Morris
//CSE 5720 - Lab 3
//Date: Fall 2025
namespace HotelManagementSystem.Server.Models
{
    public class Hotel
    {
        public int HotelId { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
        public string State { get; set; } = "";
        public string ZipCode { get; set; } = "";

        // Navigation
        public List<Room>? Rooms { get; set; }
    }
}

