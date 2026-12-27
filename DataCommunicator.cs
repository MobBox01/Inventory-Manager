using Microsoft.Data.Sqlite;
using System.Diagnostics.Eventing.Reader;
using System.Xml.Linq;


public class DataCommunicator
{
    private readonly string connectingString = "Data Source=Inventory.db;Foreign Keys=True";

    //Initialize database tables for the Users and the tables.
    public DataCommunicator()
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();

        //Token may be null because we want to redirect them to login
        string createTableSql = @"
        CREATE TABLE IF NOT EXISTS Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Username TEXT NOT NULL UNIQUE,
            Password TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Tokens (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId INTEGER NOT NULL,
            SessionToken TEXT,
            FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
        );

        CREATE TABLE IF NOT EXISTS Inventory (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            UserId INTEGER NOT NULL,
            Username TEXT NOT NULL,
            Quantity INTEGER NOT NULL,
            FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
        );";

        using var command = new SqliteCommand(createTableSql, connection);

        command.ExecuteNonQuery();

        Console.WriteLine("Tables made!");
    }

    //CREATION ----------------------------CREATION-------------------------------CREATION----------------
    //Add a new item to the inventorie's database!
    public void CreateItem(int userId, string username, int quantity)
    {
        string databaseCommand = @"INSERT INTO Inventory (UserId,Username,Quantity)
                VALUES ($UserId, $Username, $Quantity);";

        UpdateDatabase(databaseCommand, cmd => {
            cmd.Parameters.AddWithValue("$UserId", userId);
            cmd.Parameters.AddWithValue("$Username", username);
            cmd.Parameters.AddWithValue("$Quantity", quantity);
        });
    }

    public void CreateNewUser(string Username, string Password)
    {
        string databaseCommand = @"INSERT INTO Users (Username,Password)
                VALUES ($Username,$Password);";

        UpdateDatabase(databaseCommand, cmd => {
            cmd.Parameters.AddWithValue("$Username", Username);
            cmd.Parameters.AddWithValue("$Password", Password);
        });
    }

    //USer ID, item ID
    public void DeleteItem(int userID, int itemID)
    {
        string databaseCommand = @"DELETE FROM Inventory
            WHERE Id = $itemID AND UserId = $UserID;";

        UpdateDatabase(databaseCommand, cmd => {
            cmd.Parameters.AddWithValue("$UserID", userID);
            cmd.Parameters.AddWithValue("$itemID", itemID);
        });
    }

    //CHANGING ----------------------------CHANGING-------------------------------CHANGING----------------
    //Change the name of the item in the inventory
    public void ChangeItemUsername(int userID, int itemID, string newUsername)
    {
        string databaseCommand = @"UPDATE Inventory
            SET Username = $Username
            WHERE Id = $itemID AND UserId = $UserID;";

        UpdateDatabase(databaseCommand, cmd => {
            cmd.Parameters.AddWithValue("$Username", newUsername);
            cmd.Parameters.AddWithValue("$UserID", userID);
            cmd.Parameters.AddWithValue("$itemID", itemID);
        });
    }

    //Add or Subtract
    public void AddQuantity(int userID, int itemID, int addition)
    {
        //Quantity can never be under 0!
        string databaseCommand = @"UPDATE Inventory
            SET Quantity = MAX(0,Quantity + $addition)
            WHERE Id = $itemID AND UserId = $UserID;";

        UpdateDatabase(databaseCommand, cmd => {
            cmd.Parameters.AddWithValue("$addition", addition); // Fixed missing '$' prefix
            cmd.Parameters.AddWithValue("$UserID", userID);
            cmd.Parameters.AddWithValue("$itemID", itemID);
        });
    }

    public void setItemQuantity(int itemID, int userID, int setQuantity)
    {
        string databaseCommand = @"
            UPDATE Inventory
            SET Quantity = $newQuantity
            WHERE Id = $itemID AND UserId = $UserID;";

        UpdateDatabase(databaseCommand, cmd => {
            cmd.Parameters.AddWithValue("$UserID", userID);
            cmd.Parameters.AddWithValue("$itemID", itemID);
            cmd.Parameters.AddWithValue("$newQuantity", setQuantity);
        });
    }

    //READING ----------------------------READING-------------------------------READING----------------

    public List<InventoryItem> ReadInformation(int UserId)
    {
        var items = new List<InventoryItem>();
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();

        command.CommandText = @"SELECT UserId, Id, Username, Quantity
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

    //LOGIN ----------------------------LOGIN-------------------------------LOGIN----------------

    //Obtain a current session token and check 
    public string? GetUserToken(string username)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();

        command.CommandText = @"
            SELECT SessionToken
            FROM Tokens
            WHERE UserId = (SELECT Id FROM Users WHERE Username = $username)";

        command.Parameters.AddWithValue("$username", username);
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


    public void SetUserToken(string username, string newToken)
    {
        string databaseCommand = @"
        INSERT INTO Tokens (UserId, SessionToken)
        VALUES ((SELECT Id FROM Users WHERE Username = $username), $newToken);";

        UpdateDatabase(databaseCommand, cmd => {
            cmd.Parameters.AddWithValue("$newToken", newToken);
            cmd.Parameters.AddWithValue("$username", username);
        });
    }

    /**
     * Remove a user's session token, 
     * If clear is true, we will clear EVERY token tied to the user (Global logout)
     */
    public void RemoveUserToken(int userId, string sessionToken,bool clear)
    {
        string databaseCommand;
        if(clear)
        {
            databaseCommand = @"DELETE FROM Tokens
            WHERE UserId = $userID";
        }
        else
        {
            databaseCommand = @"DELETE FROM Tokens
            WHERE UserId = $userID AND  SessionToken = $sessionToken";
        }

        UpdateDatabase(databaseCommand, cmd =>
        {
            cmd.Parameters.AddWithValue("$userID", userId);
            if(!clear)
            {
                cmd.Parameters.AddWithValue("$sessionToken", sessionToken);
            }
        });
    }

    public string? GetLoginInfo(string username)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();
        using var command = connection.CreateCommand();

        string databaseCommand = @"SELECT Password
        FROM Users
        WHERE Username = $username";

        command.CommandText = databaseCommand;
        command.Parameters.AddWithValue("$username", username);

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


    //HELPER ----------------------------HELPER-------------------------------HELPER----------------

    private void UpdateDatabase(string newCommand, Action<SqliteCommand> newValue)
    {
        using var connection = new SqliteConnection(connectingString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = newCommand;

        newValue(command);

        command.ExecuteNonQuery();
    }
}