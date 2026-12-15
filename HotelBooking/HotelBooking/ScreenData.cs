
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBooking.Models;
using HotelBooking.Services;

namespace HotelBooking
{
    // One row displayed on the available rooms screen.
    public class RoomListItem
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = "";
        public string RoomType { get; set; } = "";
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public string Amenities { get; set; } = "";

        // Keep the complete room for the booking details screen.
        public Room Room { get; set; } = null!;
    }

    // Connects the screens to the database services.
    public static class ScreenData
    {
        // Searches the database for available rooms.
        public static async Task<List<RoomListItem>> SearchRoomsAsync(
            DateTime checkIn,
            DateTime checkOut,
            int guests)
        {
            return await Task.Run(() =>
            {
                var service = new BookingService();

                List<Room> rooms = service.SearchRooms(
                    checkIn,
                    checkOut,
                    guests
                );

                var list = new List<RoomListItem>();

                foreach (var room in rooms)
                {
                    list.Add(new RoomListItem
                    {
                        RoomId = room.RoomId,
                        RoomNumber = room.RoomNumber,
                        RoomType = room.RoomType,
                        Capacity = room.Capacity,
                        Price = room.PricePerNight,
                        Amenities = room.Amenities,
                        Room = room
                    });
                }

                return list;
            });
        }
    }
}
