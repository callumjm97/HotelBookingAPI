using HotelBookingApi.Data;
using HotelBookingApi.DTOs;
using HotelBookingApi.Enums;
using HotelBookingApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingApi.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingControllers : ControllerBase
{
    private readonly HotelBookingContext _context;

    public BookingControllers(HotelBookingContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all bookings (This is here for testing purposes)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult> GetBookings()
    {
        List<Booking> bookings = await _context.Bookings.ToListAsync();
        
        return Ok(bookings);
    }

    /// <summary>
    /// Get booking details by ID
    /// </summary>
    [HttpGet("{bookingId}")]
    public async Task<IActionResult> GetBookingById(Guid bookingId)
    {
        try
        {
            Booking booking = await _context.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(x => x.BookingId == bookingId);

            if (booking == null)
                return NotFound("Booking not found");

            return Ok(booking);
        }
        catch(Exception ex)
        {
            return StatusCode(500, "An error occurred");
        }
    }
    
    /// <summary>
    /// Create a new room booking
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Booking>> BookRoom([FromBody] BookingRequest bookingRequest)
    {
        try
        {
            //Check booking is valid
            if (bookingRequest.CheckOutDate <= bookingRequest.CheckInDate) 
                return BadRequest("Check out date must be after check in date");
            
            var room = await _context.Rooms.FindAsync(bookingRequest.RoomId);
            if (room == null)
                return NotFound("Room not found");
            
            if (bookingRequest.NumberOfGuests > RoomCapacities.Capacity[room.RoomType]) 
                return BadRequest($"Room capacity exceeded");
            
            var isAvailable = !await _context.Bookings
                .AnyAsync(b => b.RoomId == bookingRequest.RoomId
                               && b.CheckInDate < bookingRequest.CheckOutDate 
                               && b.CheckOutDate > bookingRequest.CheckInDate); 

            if (!isAvailable)
                return Conflict("Room is not available for the selected date range");
        
            // Create booking
            var booking = new Booking
            {
                RoomId = bookingRequest.RoomId,
                CheckInDate = bookingRequest.CheckInDate,
                CheckOutDate = bookingRequest.CheckOutDate,
                NumberOfGuests = bookingRequest.NumberOfGuests
            };

            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();
            
            return Created($"/api/bookings/{booking.BookingId}", booking);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An error occurred");
        }
    }
}