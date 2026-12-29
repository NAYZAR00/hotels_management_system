
using Hotel.ConsoleApp.Dtos;
using Hotel.ConsoleApp.Service;

DapperService server = new DapperService();

while (true)
{
    Console.WriteLine("\n===== HOTEL MANAGEMENT SYSTEM =====");
    Console.WriteLine("1. Add Room");
    Console.WriteLine("2. View All Rooms");
    Console.WriteLine("3. Search Room");
    Console.WriteLine("4. Update Room");
    Console.WriteLine("5. Delete Room");
    Console.WriteLine("6. Exit");

    Console.Write("Select option: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":

            Console.Write("Enter Room Number: ");
            string number = Console.ReadLine() ?? "";

            Console.Write("Enter Room Type: ");
            string type = Console.ReadLine() ?? "";

            Console.Write("Enter Room Price: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
            {
                Console.WriteLine("Invalid price.");
                break;
            }

            RoomDtos newRoom = new RoomDtos
            {
                RoomNumber = number,
                RoomType = type,
                Price = price,
                IsAvailable = true
            };

            try
            {
                bool added = server.AddRoom(newRoom);

                Console.WriteLine(added
                    ? "Room added successfully!"
                    : "Room was not added.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            break;

        case "2":

            try
            {
                List<RoomDtos> rooms = server.GetAllRooms();

                Console.WriteLine("\n===== ALL ROOMS =====");

                foreach (RoomDtos room in rooms)
                {
                    Console.WriteLine("----------------------");
                    Console.WriteLine($"Room ID: {room.RoomID}");
                    Console.WriteLine($"Room Number: {room.RoomNumber}");
                    Console.WriteLine($"Room Type: {room.RoomType}");
                    Console.WriteLine($"Price: {room.Price}");
                    Console.WriteLine($"Available: {room.IsAvailable}");
                }

                if (rooms.Count == 0)
                    Console.WriteLine("No rooms found.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            break;

        case "3":

            Console.Write("Enter Room Number to Search: ");
            string searchNumber = Console.ReadLine() ?? "";

            try
            {
                RoomDtos? room = server.GetRoomByNumber(searchNumber);

                if (room != null)
                {
                    Console.WriteLine("\n===== ROOM DETAILS =====");
                    Console.WriteLine($"Room ID: {room.RoomID}");
                    Console.WriteLine($"Room Number: {room.RoomNumber}");
                    Console.WriteLine($"Room Type: {room.RoomType}");
                    Console.WriteLine($"Price: {room.Price}");
                    Console.WriteLine($"Available: {room.IsAvailable}");
                }
                else
                {
                    Console.WriteLine("Room not found!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            break;

        case "4":

            Console.Write("Enter Room Number to Update: ");
            string updateNumber = Console.ReadLine() ?? "";

            Console.Write("Enter New Room Type: ");
            string newType = Console.ReadLine() ?? "";

            Console.Write("Enter New Room Price: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal newPrice) || newPrice <= 0)
            {
                Console.WriteLine("Invalid price.");
                break;
            }

            RoomDtos updateRoom = new RoomDtos
            {
                RoomNumber = updateNumber,
                RoomType = newType,
                Price = newPrice
            };

            try
            {
                bool updated = server.UpdateRoom(updateRoom);

                Console.WriteLine(updated
                    ? "Room updated successfully!"
                    : "Room not found!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            break;

        case "5":

            Console.Write("Enter Room Number to Delete: ");
            string deleteNumber = Console.ReadLine() ?? "";

            try
            {
                bool deleted = server.DeleteRoom(deleteNumber);

                Console.WriteLine(deleted
                    ? "Room deleted successfully!"
                    : "Room not found!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            break;

        case "6":

            Console.WriteLine("Exiting Hotel Management System...");
            return;

        default:

            Console.WriteLine("Invalid option.");
            break;
    }
}
