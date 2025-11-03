# Hotel Booking API

A RESTful API for checking room availability and booking rooms at a hotel, built with ASP.NET core and Entity Framework Core

## Tech Stack
- ASP.NET Core (.NET 9)
- Entity Framework Core
- SQLite Database
- Swagger/OpenAI

## Getting Started
### Prerequisites
- .NET SDK 9.0

### Installation and Running 
1. Clone the repository
2. Navigate to the project directory
3. Run the application by pressing run in your IDE or running the following code in the root directory
```
    dotnet run
```
4. Open your browser and go to 'https://localhost:5218'

The SQLite database will be created automatically during the first run, it will be saved to the root directory of this project.

## API Endpoints

### Hotels
- `GET /api/hotels?name={name}` - Find hotel by name

- `GET /api/hotels/{hotelId}/rooms/available?checkInDate=yyyy-mm-dd&checkOutDate=yyyy-mm-dd&&noOfGuests={number}` - Get available rooms for given date range

### Bookings
- `POST /api/bookings` - Create a new booking
```json
  {
    "roomId": "guid",
    "checkInDate": "2025-01-15",
    "checkOutDate": "2025-01-18",
    "numberOfGuests": 2
  }
```
- `GET /api/bookings/{bookingId}` - Get booking details
- `GET /api/bookings` - This is a test endpoint to retrieve all bookings 

### Test Data
- `POST /api/test/data` - Seed database with test data
- `DELETE /api/test/data` - Clear all data

## Testing the API
1. **Seed test data**
2. **Find the hotel** - the example hotel created is "Grand Hotel"
3. **Search for available rooms** - Use Grand Hotels hotelId
4. **Create a booking** - Use one of the available room Ids from step 3
5. **Verify booking** - Use the bookingId to verify the booking has been made

##
- No authentication required as per the spec
- I have assumed that the user can check in the same day as the room is checked out as the times wouldn't overlap in a real world scenario.