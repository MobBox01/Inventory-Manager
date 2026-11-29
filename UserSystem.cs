using Microsoft.Data.Sqlite;

public class UserSystem
{
    private DataCommunicator dataCommunicator;

    public UserSystem(DataCommunicator d)
    {
        dataCommunicator = d;
    }

    //This will create a user, debug only
    public void createNewUser(string Username, string Password)
    {
    }

    public void deleteUser(string tokenSession,int userID,string Username,string Password)
    {
        //We will add extra security to ensure that both strings match, this is temporary!
        if (dataCommunicator.getUserToken(userID) == tokenSession)
        {

        }
    }

    //We will add security later especially for string check, this is temporary 
    public bool verifyUser(string tokenSession,int userID)
    {
        string? token = dataCommunicator.getUserToken(userID);
        if ((token != null) && token == tokenSession)
        {
            return true;
        }
        return false;
    }

    public void generateSessionToken()
    {

    }

    public void removeSessionToken()
    {

    }
    

    
    public bool isThereSessionToken()
    {

        return true;
    }

    //Idea: web holds onto tokens and user ID
}

