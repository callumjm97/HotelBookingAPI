using HotelBookingApi.Data;
using HotelBookingApi.Enums;
using HotelBookingApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingApi.Controllers;

[ApiController]
[Route("api/test")]
public class TestDataController : ControllerBase
{
    private readonly HotelBookingContext _context;
    
    public TestDataController(HotelBookingContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Seed database with test data
    /// </summary>
    [HttpDelete("data")]
    public async Task<ActionResult> ResetData()
    {
        try
        {
            //Delete all data
            _context.Hotels.RemoveRange(_context.Hotels);
            _context.Rooms.RemoveRange(_context.Rooms);
            _context.Bookings.RemoveRange(_context.Bookings);

            await _context.SaveChangesAsync();
            return Ok("All data cleared");
        }
        catch(Exception ex)
        {
            return BadRequest();
        }
    }
    
    /// <summary>
    /// Clear all data from database
    /// </summary>
    [HttpPost("data")]
    public async Task<ActionResult> CreateTestData()
    {
        try
        {
            if (await _context.Hotels.AnyAsync())
            {
                return BadRequest("Data already exists. Call DELETE /api/test/data first.");
            }
            
            var hotel = new Hotel
            {
                Name = "Grand Hotel",
                RoomCount = 6,
                Rooms = new List<Room>
                {
                    new Room { RoomType = RoomType.Single },
                    new Room { RoomType = RoomType.Single },
                    new Room { RoomType = RoomType.Double },
                    new Room { RoomType = RoomType.Double },
                    new Room { RoomType = RoomType.Deluxe },
                    new Room { RoomType = RoomType.Deluxe }
                }
            };
    
            _context.Hotels.Add(hotel);
            await _context.SaveChangesAsync();
            
            var firstRoom = hotel.Rooms[0];  
            var doubleRoom = hotel.Rooms[2];
            var deluxeRoom = hotel.Rooms[4];  
            var booking = new Booking
            {
                RoomId = firstRoom.RoomId,  
                CheckInDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
                CheckOutDate = DateOnly.FromDateTime(DateTime.Now.AddDays(3)),
                NumberOfGuests = 1
            };
    
            var booking2 = new Booking
            {
                RoomId = doubleRoom.RoomId,  
                CheckInDate = DateOnly.FromDateTime(DateTime.Now.AddDays(4)),
                CheckOutDate = DateOnly.FromDateTime(DateTime.Now.AddDays(7)),
                NumberOfGuests = 2
            };
            
            var booking3 = new Booking
            {
                RoomId = deluxeRoom.RoomId,  
                CheckInDate = DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
                CheckOutDate = DateOnly.FromDateTime(DateTime.Now.AddDays(3)),
                NumberOfGuests = 4
            };
            _context.Bookings.AddRange(booking, booking2, booking3);
            
            await _context.SaveChangesAsync();
            return Ok("Test data seeded correctly");
        }
        catch (Exception ex)
        {
            return BadRequest();
        }
    }
}