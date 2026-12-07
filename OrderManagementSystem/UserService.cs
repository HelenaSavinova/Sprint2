public class UserService
{

    public List<string> rawStringUsers = new()
    {
    "id,name,notificationType",
    "1,John Smith,Email",
    "2,Emma Johnson,Sms",
    "3,Michael Brown,Phone",
    "4,Sophia Davis,Email",
    "5,James Wilson,Sms",
    "6,Olivia Taylor,Phone",
    "7,William Anderson,Email",
    "8,Ava Thomas,Sms",
    "9,Robert Jackson,Phone",
    "10,Isabella White,Email",
    "11,David Harris,Sms",
    "12,Mia Martin,Phone",
    "13,Daniel Thompson,Email",
    "14,Charlotte Garcia,Sms",
    "15,Lucas Martinez,Phone"
    };

    public void FormatRawUsersToUsers()
    {
        rawStringUsers.Split(',');
    }

    List<User> users = new List<User>();

    public List<User> ReturnAllAvailableUsers()
    {
        return users;
    }
    public User? FindUserById(int userId)
    {
        User? u = users.Find(user => user.Id == userId);
        return u;
    }
}