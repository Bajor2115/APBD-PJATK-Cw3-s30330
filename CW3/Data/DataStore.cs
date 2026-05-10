using RoomReservationApp.Models;

namespace RoomReservationApp.Data;

public static class DataStore
{
    private static int _nextRoomId = 6;
    private static int _nextReservationId = 7;

    public static List<Room> Rooms { get; } =
    [
        new Room { Id = 1, Name = "Aula A1",       BuildingCode = "A", Floor = 0, Capacity = 120, HasProjector = true,  IsActive = true  },
        new Room { Id = 2, Name = "Lab 204",        BuildingCode = "B", Floor = 2, Capacity = 24,  HasProjector = true,  IsActive = true  },
        new Room { Id = 3, Name = "Sala konf. 310", BuildingCode = "A", Floor = 3, Capacity = 16,  HasProjector = false, IsActive = true  },
        new Room { Id = 4, Name = "Sala 101",       BuildingCode = "C", Floor = 1, Capacity = 40,  HasProjector = true,  IsActive = false },
        new Room { Id = 5, Name = "Lab 105",        BuildingCode = "B", Floor = 1, Capacity = 30,  HasProjector = true,  IsActive = true  }
    ];

    public static List<Reservation> Reservations { get; } =
    [
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Nowak",      Topic = "Wykład z C#",              Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(8, 0),  EndTime = new TimeOnly(10, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 1, OrganizerName = "Anna Kowalska",  Topic = "Warsztaty z HTTP i REST",  Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 30), EndTime = new TimeOnly(12, 30), Status = "planned"   },
        new Reservation { Id = 3, RoomId = 2, OrganizerName = "Piotr Wiśniewski", Topic = "Konsultacje projektowe", Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(15, 30), Status = "confirmed" },
        new Reservation { Id = 4, RoomId = 3, OrganizerName = "Maria Zielińska", Topic = "Spotkanie zespołu",       Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(9, 0),  EndTime = new TimeOnly(10, 0), Status = "planned"   },
        new Reservation { Id = 5, RoomId = 5, OrganizerName = "Tomasz Kamiński", Topic = "Warsztaty Docker",         Date = new DateOnly(2026, 5, 13), StartTime = new TimeOnly(12, 0), EndTime = new TimeOnly(14, 0), Status = "confirmed" },
        new Reservation { Id = 6, RoomId = 2, OrganizerName = "Ewa Nowicka",    Topic = "Code review sesja",        Date = new DateOnly(2026, 5, 14), StartTime = new TimeOnly(16, 0), EndTime = new TimeOnly(17, 30), Status = "cancelled" }
    ];

    public static int NextRoomId() => _nextRoomId++;
    public static int NextReservationId() => _nextReservationId++;
}
