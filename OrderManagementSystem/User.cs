using System.Security.Principal;

public class User
{   
    private int id;
    public int Id {
        get {
            return id;
            }
        set
        {
            if (id > 0) 
            {
                id = value;
            }
            else
            {
                Console.WriteLine($"{id} is not valid");
            }
        }
    }

    public string Name {get; set;}

    private string notificationType;
    public string NotificationType {
        get {
            return notificationType;
            } 
        set
        {
            string[] validNotificationTypes = {"Email", "Sms", "Phone"};
            if (Array.IndexOf(validNotificationTypes, value) >= 0)
            {
                notificationType = value;
            }
            else
            {
                notificationType = "Invalid notification type";
            }
        }
    }

    public User(int id, string name, string notificationType){
        Id = id;
        Name = name;
        NotificationType = notificationType;
    }
}

