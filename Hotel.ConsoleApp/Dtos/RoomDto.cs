namespace Hotel.ConsoleApp.Dtos;

public class RoomDtos
{
    public int RoomID { get; set; }

    public string RoomNumber { get; set; } = "";

    public string RoomType { get; set; } = "";

    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }
}