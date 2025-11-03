
using System.Text.Json.Serialization;

namespace HotelBookingApi.Models;

public class Booking
{
    public Guid BookingId { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public Guid RoomId { get; set; }
    [JsonIgnore]
    public Room Room { get; set; }
    public int NumberOfGuests { get; set; }
}