using HotelBookingApi.Data;
using HotelBookingApi.Enums;
using HotelBookingApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingApi.Controllers;

[ApiController]
[Route("api/hotels")]
public class HotelsController : ControllerBase
{
    private readonly HotelBookingContext _context;

    public HotelsController(HotelBookingContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// Get hotel by name
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<Hotel>> GetHotelByName(string name)
    {
        try
        {
            var hotel = await _context.Hotels
                .Include(h => h.Rooms)
                .FirstOrDefaultAsync(h => h.Name == name);

            if (hotel == null)
                return NotFound("Hotel could not be found");

            return Ok(hotel);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred");
        }
    }
    
    /// <summary>
    /// Get all available rooms at a hotel
    /// </summary>
    [HttpGet("{hotelId}/rooms/available")]
    public async Task<ActionResult<List<Room>>> GetAvailableRooms(
        Guid hotelId,
        [FromQuery] DateOnly checkInDate,
        [FromQuery] DateOnly checkOutDate,
        [FromQuery] int noOfGuests)
    {
        try
        {
            var potentialRooms = await _context.Rooms
                .Include(r => r.Bookings)
                .Where(r => r.HotelId == hotelId
                            && !r.Bookings.Any(b =>
                                b.CheckInDate < checkOutDate
                                && b.CheckOutDate > checkInDate))
                .ToListAsync();

            var availableRooms = potentialRooms
                .Where(r => RoomCapacities.Capacity[r.RoomType] >= noOfGuests)
                .ToList();

            if (availableRooms.Count == 0)
                return NotFound("No rooms available");

            return Ok(availableRooms);
        }
        catch(Exception ex)
        {
            return StatusCode(500, "An error occurred");
        }
    }
}