
using Dapper;
using Hotel.ConsoleApp.Dtos;


using Microsoft.Data.SqlClient;

namespace Hotel.ConsoleApp.Service;

public class DapperService
{
    private readonly string connectionString =
        "Server=localhost,1433;Database=RentalDB;User Id=sa;Password=sasa@123;TrustServerCertificate=True;";

    public SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }

    // 1. Get all rooms
    public List<RoomDtos> GetAllRooms()
    {
        string query = """
            SELECT
                RoomId AS RoomID,
                RoomNumber,
                RoomType,
                MonthlyRent AS Price,
                IsAvailable
            FROM Rooms
            ORDER BY RoomNumber
            """;

        using var connection = GetConnection();

        return connection.Query<RoomDtos>(query).ToList();
    }

    // 2. Add room
    public bool AddRoom(RoomDtos room)
    {
        string query = """
            INSERT INTO Rooms
            (RoomNumber, RoomType, MonthlyRent, IsAvailable)
            VALUES
            (@RoomNumber, @RoomType, @Price, @IsAvailable)
            """;

        using var connection = GetConnection();

        return connection.Execute(query, room) > 0;
    }

    // 3. Search room
    public RoomDtos? GetRoomByNumber(string roomNumber)
    {
        string query = """
            SELECT
                RoomId AS RoomID,
                RoomNumber,
                RoomType,
                MonthlyRent AS Price,
                IsAvailable
            FROM Rooms
            WHERE RoomNumber = @RoomNumber
            """;

        using var connection = GetConnection();

        return connection.QueryFirstOrDefault<RoomDtos>(
            query,
            new { RoomNumber = roomNumber }
        );
    }

    // 4. Update room
    public bool UpdateRoom(RoomDtos room)
    {
        string query = """
            UPDATE Rooms
            SET
                RoomType = @RoomType,
                MonthlyRent = @Price
            WHERE RoomNumber = @RoomNumber
            """;

        using var connection = GetConnection();

        return connection.Execute(query, room) > 0;
    }

    // 5. Delete room
    public bool DeleteRoom(string roomNumber)
    {
        string query = """
            DELETE FROM Rooms
            WHERE RoomNumber = @RoomNumber
            """;

        using var connection = GetConnection();

        return connection.Execute(
            query,
            new { RoomNumber = roomNumber }
        ) > 0;
    }
}
