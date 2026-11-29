using Microsoft.Data.Sqlite;
using System.Diagnostics.Eventing.Reader;


public class DataCommunicator
{
    private readonly string connectingString = "Data Source=Inventory.db";


    //Initialize database tables for the Users and the tables.
    public DataCommunicator()
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();


        //Token may be null because we want to redirect them to login
        string createTableSql = @"
        CREATE TABLE IF NOT EXISTS Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Password TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Token (
            UserId INTEGER NOT NULL,
            SessionToken TEXT,
            FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
        );

        CREATE TABLE IF NOT EXISTS Inventory (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId INTEGER NOT NULL,
            Name TEXT NOT NULL,
            Quantity INTEGER NOT NULL,
            FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
        );";

        using var command = new SqliteCommand(createTableSql, connection);

        command.ExecuteNonQuery();

        Console.WriteLine("Tables made!");
    }


    //Add a new item to the inventorie's database!
    public void CreateItem(int userId,string name,int quantity)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = @"INSERT INTO Inventory (UserId,Name,Quantity)
                VALUES ($UserId, $Name, $Quantity);";

        command.Parameters.AddWithValue("$UserId", userId);
        command.Parameters.AddWithValue("$Name", name);
        command.Parameters.AddWithValue("$Quantity",quantity);

        command.ExecuteNonQuery();
    }

    //This will create a user, debug only
    public void createNewUser(string Username, string Password)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();

        command.CommandText = @"INSERT INTO Users (Name,Password)
                VALUES ($Name,$Password);";

        command.Parameters.AddWithValue("$Name", Username);
        command.Parameters.AddWithValue("$Password", Password);

        command.ExecuteNonQuery();
    }


    /// <summary>
    /// Reads from the database and finds the appropiate user and obtains their items
    /// </summary>
    /// <param name="UserId"></param>
    /// <returns>A new List containing all items tied to a user</returns>
    public List<InventoryItem> ReadInformation(int UserId)
    {
        var items = new List<InventoryItem>();
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();

        command.CommandText = @"SELECT UserId, Id, Name, Quantity
                                FROM Inventory
                                WHERE UserId = $UserId;";

        command.Parameters.AddWithValue("$UserId", UserId);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            items.Add(new InventoryItem()
            {
                userID = reader.GetInt32(0),
                Id = reader.GetInt32(1),
                name = reader.GetString(2),
                quantity = reader.GetInt32(3)
            });
        }

        return items;
    }

    //Change the name of the item in the inventory
    public void ChangeItemName(int userID,int itemID, string newName)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();

        command.CommandText = @"UPDATE Inventory
            SET Name = $Name
            WHERE Id = $itemID AND UserId = $UserID;";

        command.Parameters.AddWithValue("$Name", newName);
        command.Parameters.AddWithValue("$UserID", userID);
        command.Parameters.AddWithValue("$itemID", itemID); 

        command.ExecuteNonQuery();
    }


    //Add or Subtract
    public void AddQuantity(int userID, int itemID, int addition)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();

        //Quantity can never be under 0!
        command.CommandText = @"UPDATE Inventory
            SET Quantity = MAX(0,Quantity + $addition)
            WHERE Id = $itemID AND UserId = $UserID;";

        command.Parameters.AddWithValue("$addition", addition);
        command.Parameters.AddWithValue("$UserID", userID);
        command.Parameters.AddWithValue("$itemID", itemID);

        command.ExecuteNonQuery();
    }

    //USer ID, item ID
    public void DeleteItem(int userID, int itemID)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();

        command.CommandText = @"DELETE FROM Inventory
            WHERE Id = $itemID AND UserId = $UserID;";

        command.Parameters.AddWithValue("$UserID", userID);
        command.Parameters.AddWithValue("$itemID", itemID);

        command.ExecuteNonQuery();
    }

    public void setItemQuantity(int itemID, int userID, int setQuantity)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Inventory
            SET Quantity = $newQuantity
            WHERE Id = $itemID AND UserId = $UserID;";

        command.Parameters.AddWithValue("$UserID", userID);
        command.Parameters.AddWithValue("$itemID", itemID);
        command.Parameters.AddWithValue("$newQuantity", setQuantity);

        command.ExecuteNonQuery();
    }

    //Obtain a current session token and check 
    //NEVER return the token outside of Warehouse
    public string? getUserToken(int userID)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();
        using var reader = command.ExecuteReader();

        //Find the user ID tokenvvfv
        command.CommandText = @"
            SELECT SessionToken
            FROM Token
            WHERE userId == $userID";

        command.Parameters.AddWithValue("$userID", userID);
        var result = command.ExecuteScalar();

        if (result != null)
        {
            return Convert.ToString(result);
        }
        else
        {
            return null;
        }
    }

    public void setUserToken(int userID)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();
        using var reader = command.ExecuteReader();

        //Find the user ID token
        command.CommandText = @"
            UPDATE Token
            SET SessionToken = $newToken
            WHERE userId == userID";

        command.ExecuteNonQuery();
    }


    //Request to read the username and password and check 
}