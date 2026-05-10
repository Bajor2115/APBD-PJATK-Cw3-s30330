using System.ComponentModel.DataAnnotations;

namespace RoomReservationApp.Models;

public class Reservation : IValidatableObject
{
    public int Id { get; set; }

    public int RoomId { get; set; }

    [Required, MaxLength(200)]
    public string OrganizerName { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Topic { get; set; } = string.Empty;

    [Required]
    public DateOnly Date { get; set; }

    [Required]
    public TimeOnly StartTime { get; set; }

    [Required]
    public TimeOnly EndTime { get; set; }

    [Required, RegularExpression("^(planned|confirmed|cancelled)$",
        ErrorMessage = "Status must be 'planned', 'confirmed' or 'cancelled'.")]
    public string Status { get; set; } = "planned";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "EndTime must be later than StartTime.",
                [nameof(EndTime), nameof(StartTime)]
            );
        }
    }
}
