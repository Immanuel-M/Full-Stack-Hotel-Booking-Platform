//Author: Immanuel Morris
//CSE 5720 - Lab 3
//Date: Fall 2025
namespace HotelManagementSystem.Server.Models
{
    public class Guest
    {
        public int GuestId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
    }
}
