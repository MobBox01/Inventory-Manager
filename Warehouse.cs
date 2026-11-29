
public class Warehouse
{
    private UserSystem user;
    private DataCommunicator dataCommunicator;
    public Warehouse()
    {
        var dataCommunicator = new DataCommunicator();

        user = new UserSystem(dataCommunicator);
    }


    //Push in a UserID and tokenSession 
    //We willverify what the User's current tokenSession is while looking at what we have stored
    public void newLogin()
    {

    }

    public void newItem(string tokenSession,int userID,string itemName, int itemQuantity)
    {
        if(user.verifyUser(tokenSession,userID))
        {
            dataCommunicator.CreateItem(userID,itemName,itemQuantity);
        }
    }

    public void addToItem(string tokenSession, int userID,int itemID, int addition)
    {
        if (user.verifyUser(tokenSession, userID))
        {
            dataCommunicator.AddQuantity(userID,itemID,addition);
        }
    }


    public void deleteItem(string tokenSession, int userID, int itemID)
    {
        if (user.verifyUser(tokenSession, userID))
        {
            dataCommunicator.DeleteItem(userID,itemID);
        }
    }

    public void setNewQuantity(string tokenSession, int userID, int itemID,int newQuantity)
    {
        if (user.verifyUser(tokenSession, userID))
        {
            dataCommunicator.setItemQuantity(userID,itemID,newQuantity);
        }
    }
}
