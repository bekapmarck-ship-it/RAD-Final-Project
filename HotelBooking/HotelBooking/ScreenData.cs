using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HotelBooking
{
    // one row in the room list. the screens only use this class, so when the real
    // Room model is ready you just map it to this in SearchRoomsAsync below
    public class RoomListItem
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = "";
        public string RoomType { get; set; } = "";
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public string Amenities { get; set; } = "";
    }

    // the ONLY place where the screens talk to the database code.
    // right now it returns fake data. when Angel's and Kevin's code is merged,
    // swap the two TODOs below and nothing else needs to change
    public static class ScreenData
    {
        // used by BaseForm for the header name
        public static string GetHotelName()
        {
            // TODO (after Angel's SettingsRepository is merged):
            // return SettingsRepository.Get().HotelName;
            return "The Hotel";
        }

        // used by SearchForm. runs on a background thread so the window never freezes.
        // throw an Exception with a clear message for bad input, SearchForm shows it in the red label
        public static async Task<List<RoomListItem>> SearchRoomsAsync(DateTime checkIn, DateTime checkOut, int guests)
        {
            // TODO (after Kevin's BookingService is merged): delete everything below and use
            // return await Task.Run(() =>
            // {
            //     var rooms = BookingService.SearchRooms(checkIn, checkOut, guests);
            //     var list = new List<RoomListItem>();
            //     foreach (var r in rooms)
            //         list.Add(new RoomListItem { RoomId = r.Id, RoomNumber = r.RoomNumber, RoomType = r.Type,
            //                                     Capacity = r.Capacity, Price = r.Price, Amenities = r.Amenities });
            //     return list;
            // });
            // (rename r.Id, r.RoomNumber, etc. to match Kevin's Room model)

            // fake version: same checks the real service will do
            if (checkOut <= checkIn) throw new Exception("Check-out must be after check-in.");
            if (checkIn < DateTime.Today) throw new Exception("Check-in can't be in the past.");
            if (guests < 1) throw new Exception("Guests must be at least 1.");

            await Task.Delay(800); // pretend the database is thinking

            var all = new List<RoomListItem>
            {
                new RoomListItem { RoomId = 1, RoomNumber = "101", RoomType = "Single",  Capacity = 1, Price = 95m,  Amenities = "Wi-Fi, TV" },
                new RoomListItem { RoomId = 2, RoomNumber = "102", RoomType = "Double",  Capacity = 2, Price = 120m, Amenities = "Wi-Fi, TV, Coffee maker" },
                new RoomListItem { RoomId = 3, RoomNumber = "103", RoomType = "Double",  Capacity = 2, Price = 125m, Amenities = "Wi-Fi, TV, Desk" },
                new RoomListItem { RoomId = 4, RoomNumber = "201", RoomType = "Queen",   Capacity = 2, Price = 150m, Amenities = "Wi-Fi, TV, Mini fridge" },
                new RoomListItem { RoomId = 5, RoomNumber = "202", RoomType = "King",    Capacity = 2, Price = 175m, Amenities = "Wi-Fi, TV, Balcony" },
                new RoomListItem { RoomId = 6, RoomNumber = "203", RoomType = "Twin",    Capacity = 3, Price = 165m, Amenities = "Wi-Fi, TV, Desk" },
                new RoomListItem { RoomId = 7, RoomNumber = "301", RoomType = "Family",  Capacity = 4, Price = 210m, Amenities = "Wi-Fi, TV, Kitchenette" },
                new RoomListItem { RoomId = 8, RoomNumber = "302", RoomType = "Suite",   Capacity = 4, Price = 320m, Amenities = "Wi-Fi, TV, Balcony, Jacuzzi" },
            };

            // only rooms that fit the guests (try 5 or more guests to see the empty message)
            return all.FindAll(r => r.Capacity >= guests);
        }
    }
}
