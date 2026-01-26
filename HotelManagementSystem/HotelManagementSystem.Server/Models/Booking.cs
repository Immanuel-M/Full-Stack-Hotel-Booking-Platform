//Author: Immanuel Morris
//CSE 5720 - Lab 3
//Date: Fall 2025
namespace HotelManagementSystem.Server.Models
{
    public class Booking
    {
        public int HotelNo { get; set; }
        public int GuestNo { get; set; }
        public int RoomNo { get; set; }

        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
    }
}
