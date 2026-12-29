namespace Hotel.ConsoleApp.Dto;

public class RoomDto
{
    public int RoomID { get; set; }

    public string RoomNumber { get; set; } = "";

    public string RoomType { get; set; } = "";

    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }
}