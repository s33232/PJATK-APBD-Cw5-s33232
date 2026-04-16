using System;
using System.Collections.Generic;
using TrainingCenterAPI.Models;

namespace TrainingCenterAPI.Data
{
    public static class StaticDataStore
    {
        public static List<Room> Rooms { get; set; } = new List<Room>
        {
            new Room { Id = 1, Name = "Sala A1", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
            new Room { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
            new Room { Id = 3, Name = "Sala B1", BuildingCode = "B", Floor = 1, Capacity = 15, HasProjector = false, IsActive = true },
            new Room { Id = 4, Name = "Aula Główna", BuildingCode = "C", Floor = 0, Capacity = 150, HasProjector = true, IsActive = true },
            new Room { Id = 5, Name = "Sala Remont", BuildingCode = "A", Floor = 3, Capacity = 20, HasProjector = false, IsActive = false }
        };

        public static List<Reservation> Reservations { get; set; } = new List<Reservation>
        {
            new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Szkolenie BHP", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(10, 0, 0), Status = "confirmed" },
            new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Nowak", Topic = "Warsztaty C#", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(10, 30, 0), EndTime = new TimeSpan(15, 0, 0), Status = "confirmed" },
            new Reservation { Id = 3, RoomId = 4, OrganizerName = "Piotr Wiśniewski", Topic = "Wykład otwarty", Date = new DateTime(2026, 5, 12), StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(14, 0, 0), Status = "planned" },
            new Reservation { Id = 4, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Spotkanie zespołu", Date = new DateTime(2026, 5, 15), StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 0, 0), Status = "cancelled" }
        };
    }
}