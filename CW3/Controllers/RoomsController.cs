using Microsoft.AspNetCore.Mvc;
using RoomReservationApp.Data;
using RoomReservationApp.Models;

namespace RoomReservationApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var rooms = DataStore.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly.HasValue && activeOnly.Value)
            rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms);
    }
    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
            return NotFound(new { message = $"Room with id {id} not found." });

        return Ok(room);
    }
    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding([FromRoute] string buildingCode)
    {
        var rooms = DataStore.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase));

        return Ok(rooms);
    }
    [HttpPost]
    public IActionResult Add([FromBody] Room room)
    {
        room.Id = DataStore.NextRoomId();
        DataStore.Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }
    [HttpPut("{id:int}")]
    public IActionResult Update([FromRoute] int id, [FromBody] Room room)
    {
        var existing = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (existing is null)
            return NotFound(new { message = $"Room with id {id} not found." });

        existing.Name = room.Name;
        existing.BuildingCode = room.BuildingCode;
        existing.Floor = room.Floor;
        existing.Capacity = room.Capacity;
        existing.HasProjector = room.HasProjector;
        existing.IsActive = room.IsActive;

        return Ok(existing);
    }
    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var existing = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (existing is null)
            return NotFound(new { message = $"Room with id {id} not found." });
        
        var hasFutureReservations = DataStore.Reservations
            .Any(res => res.RoomId == id && res.Date >= DateOnly.FromDateTime(DateTime.Today));

        if (hasFutureReservations)
            return Conflict(new { message = "Cannot delete room with future reservations." });

        DataStore.Rooms.Remove(existing);
        return NoContent();
    }
}
