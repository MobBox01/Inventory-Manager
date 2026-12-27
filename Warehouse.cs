
public class Warehouse
{
    //TODO: Password hashing
    private DataCommunicator dataCommunicator = new DataCommunicator();



    //Verify login 
    /*
 * User logged:
What if multiple devices
 */
    


    public void CreateUser(string username,string password)
    {
        dataCommunicator.CreateNewUser(username, password);
    }


    //Invalidate tokens after 30 days
    //Because login, there is no token next
    public void LoginRequest(string username, string password)
    {
        string? information = dataCommunicator.GetLoginInfo(username);
        if (information != null && information == password)
        {
            string? test = GenerateSessionToken(username);
            //New session token
            Console.WriteLine("Login success!");
            //DEBUG
            Console.WriteLine("Generating session token..." + "\nNew token: " + test);
        }
        else
        {
            Console.WriteLine("Access denied");
        }
    }

    //PENDING
    private string? GenerateSessionToken(string username)
    {
        //Generate a token (TEST)

        string newToken = "testToken";
        dataCommunicator.SetUserToken(username, newToken);

        return dataCommunicator.GetUserToken(username);
    }

    //Reverse of newlogin ig?
    private void logout(int userId, string sessionToken)
    {

    }


    //This will create a user, debug only
    private void createNewUser(string Username, string Password)
    {
    }

    private void deleteUser(string tokenSession, int userID, string Username, string Password)
    {
    }

    private bool verifyUser(string tokenSession, int userID)
    {
        return false;
    }



    private void removeSessionToken(string tokenSession, int userID)
    {
    }


    //Does the user have a session token in the first place?
    private void isThereSessionToken(int userID)
    {

    }    //Idea: web holds onto tokens and user ID


}