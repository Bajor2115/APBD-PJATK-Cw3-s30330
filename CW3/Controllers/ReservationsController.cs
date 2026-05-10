using Microsoft.AspNetCore.Mvc;
using RoomReservationApp.Data;
using RoomReservationApp.Models;

namespace RoomReservationApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{

    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = DataStore.Reservations.AsEnumerable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrEmpty(status))
            reservations = reservations.Where(r =>
                r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations);
    }
    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
            return NotFound(new { message = $"Reservation with id {id} not found." });

        return Ok(reservation);
    }
    [HttpPost]
    public IActionResult Add([FromBody] Reservation reservation)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
            return NotFound(new { message = $"Room with id {reservation.RoomId} not found." });

        if (!room.IsActive)
            return BadRequest(new { message = "Cannot create reservation for an inactive room." });

        var conflict = DataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.Status != "cancelled" &&
            r.StartTime < reservation.EndTime &&
            r.EndTime > reservation.StartTime);

        if (conflict)
            return Conflict(new { message = "This room already has a reservation at the requested time." });

        reservation.Id = DataStore.NextReservationId();
        DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }
    [HttpPut("{id:int}")]
    public IActionResult Update([FromRoute] int id, [FromBody] Reservation reservation)
    {
        var existing = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing is null)
            return NotFound(new { message = $"Reservation with id {id} not found." });

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
            return NotFound(new { message = $"Room with id {reservation.RoomId} not found." });
        var conflict = DataStore.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.Status != "cancelled" &&
            r.StartTime < reservation.EndTime &&
            r.EndTime > reservation.StartTime);

        if (conflict)
            return Conflict(new { message = "This room already has a reservation at the requested time." });

        existing.RoomId = reservation.RoomId;
        existing.OrganizerName = reservation.OrganizerName;
        existing.Topic = reservation.Topic;
        existing.Date = reservation.Date;
        existing.StartTime = reservation.StartTime;
        existing.EndTime = reservation.EndTime;
        existing.Status = reservation.Status;

        return Ok(existing);
    }
    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var existing = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing is null)
            return NotFound(new { message = $"Reservation with id {id} not found." });

        DataStore.Reservations.Remove(existing);
        return NoContent();
    }
}
