namespace HotelBookingApi.Models;

public class Hotel
{ 
    public Guid HotelId { get; set; }
    public string Name { get; set; }
    public int RoomCount { get; set; } = 6;
    public List<Room> Rooms { get; set; }
}