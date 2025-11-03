using System.Text.Json.Serialization;
using HotelBookingApi.Enums;

namespace HotelBookingApi.Models;

public class Room
{
    public Guid RoomId { get; set; }
    public RoomType RoomType { get; set; }
    public Guid HotelId { get; set; }
    [JsonIgnore]
    public Hotel Hotel { get; set; }
    [JsonIgnore]
    public List<Booking> Bookings { get; set; }
}