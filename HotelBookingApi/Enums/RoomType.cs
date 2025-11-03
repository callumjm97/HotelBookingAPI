namespace HotelBookingApi.Enums;

public enum RoomType
{
    Single,
    Double,
    Deluxe
}

public static class RoomCapacities
{
    public static readonly Dictionary<RoomType, int> Capacity = new()
    {
        { RoomType.Single, 1 },
        { RoomType.Double, 2 },
        { RoomType.Deluxe, 4 }
    };
}