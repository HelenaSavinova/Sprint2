
class Program
{
    static void Main()
    {
        //     Console.WriteLine("Welcome to the Contact Directory!");
        //     List<string> contacts = new List<string>();

        //     contacts.Add("Anna");
        //     contacts.Add("John");
        //     contacts.Add("Peter");

        //     Console.WriteLine(contacts);
        //     Console.WriteLine(contacts.Count);
        //     Console.WriteLine(contacts[1]);

        //     //Updating an item
        //     contacts[1] = "Michael";
        //     Console.WriteLine(contacts[1]);
        //     //System.ArgumentOutOfRangeException
        //     //Console.WriteLine(contacts[10]);

        //     Console.WriteLine(contacts.Remove("John"));
        //     //System.ArgumentOutOfRangeException
        //     //contacts.RemoveAt(10);
        //     contacts.RemoveAt(1);
        //     Console.WriteLine(contacts.Count);

        //     bool exists = contacts.Contains("Anna");
        //     Console.WriteLine($"Is Anna exists? -  {exists}");

        //     bool exists1 = contacts.Contains("David");
        //     Console.WriteLine($"Is David exists? -  {exists1}");

        //    //If the contacts list contains Anna, print "Contact found!". 
        //    // Otherwise, print "Contact not found!".
        //     if (contacts.Contains("Anna"))
        //     {
        //         Console.WriteLine("Contact found!");
        //     }
        //     else
        //     {
        //         Console.WriteLine("Contact not found!");
        //     }

        //     //For each string called contact in the contacts list, 
        //     // execute the code inside the curly brackets.
        //     foreach (string contact in contacts)
        //     {
        //         Console.WriteLine(contact);
        //     }

        List<string> contacts = new List<string>();

        // 1. Add three contacts here
        contacts.Add("Anton");
        contacts.Add("Olena");
        contacts.Add("Varvara");

        // 2. Print all contacts using foreach
        foreach (string contact in contacts)
        {
            Console.WriteLine(contact);
        }

        // 3. Print the number of contacts
        Console.WriteLine(contacts.Count);

        // 4. Check whether Olena exists
        if (contacts.Contains("Olena"))
        {
            Console.WriteLine("Olena exists!");
        }

        // 5. Remove John
        contacts.Remove("Anton");

        // 6. Print the updated list
        foreach (string contact in contacts)
        {
            Console.WriteLine(contact);
        }

        Console.WriteLine("_______________manages registered users_______________");
        //Create the list
        List<string> usernames = new List<string> { "admin", "tester01", "tester02", "guest", "admin" };

        //Print all usernames
        foreach (string username in usernames)
        {
            Console.WriteLine(username);
        }

        //Print how many usernames are stored
        Console.WriteLine(usernames.Count);

        //Check whether "tester01" exists
        Console.WriteLine($"Is tester01 exists? - {usernames.Contains("tester01")}");

        //Remove "guest"
        usernames.Remove("guest");

        //Check whether "unknown" exists
        Console.WriteLine($"Is unknown exists? - {usernames.Contains("unknown")}");

        //Print the updated list
        foreach (string username in usernames)
        {
            Console.WriteLine(username);
        }

        Console.WriteLine(IsUserExistsMessage(usernames, "tester01"));
        Console.WriteLine(IsUserExistsMessage(usernames, "unknown"));

        //DICTIONARY
        Console.WriteLine("_______________Working with Dictionary_______________");

        Dictionary<int, string> contactsDic = new Dictionary<int, string>();

        contactsDic.Add(101, "Anna");
        contactsDic.Add(102, "John");
        contactsDic.Add(103, "Peter");
        Console.WriteLine(contactsDic.Count);
        Console.WriteLine(contactsDic[102]);


        string name;
        bool found = contactsDic.TryGetValue(105, out name);
        Console.WriteLine(found);
        Console.WriteLine(name);

        //Use if/else with TryGetValue
        string name1;
        bool found1 = contactsDic.TryGetValue(999, out name1);

        if (found1)
        {
            Console.WriteLine(name1);
        }
        else
        {
            Console.WriteLine("Contact not found");
        }

        //Update existing value: Find key 101 and change its value to Olena.
        contactsDic[101] = "Olena";
        Console.WriteLine(contactsDic[101]);

        //If the key doesn't exist, assignment creates a new entry.
        contactsDic[104] = "Anton";
        Console.WriteLine(contactsDic[104]);

        //A dictionary does not allow two entries with the same key.
        contactsDic.Add(201, "Anna");
        // contactsDic.Add(201, "Olena");

        //However, two different keys can have the same value:
        contactsDic.Add(105, "Anna");
        Console.WriteLine(contactsDic[105]);

        //Remove an item from a Dictionary
        bool removed = contactsDic.Remove(102);
        Console.WriteLine(removed);

        //Iterate through a Dictionary using foreach
        foreach (KeyValuePair<int, string> contact in contactsDic)
        {
            Console.WriteLine(contact.Key + " - " + contact.Value);
        }



        Console.WriteLine("_______________Dictionaty exercise_______________");
        //Create a dictionary.
        Dictionary<int, string> dictionaryEx = new Dictionary<int, string>()
        {
            {201, "Michael"}, {202, "Sarah"}, {203, "David"}
        };
        //Search for contact ID 202.
        SearchForContact(202, dictionaryEx);

        //Search for contact ID 999.
        SearchForContact(999, dictionaryEx);

        //Update contact 201 to Michael Brown.
        dictionaryEx[201] = "Michael Brown";

        //Remove contact 203.
        dictionaryEx.Remove(203);

        //Print the final dictionary.
        foreach (KeyValuePair<int, string> user in dictionaryEx)
        {
            Console.WriteLine($"{user.Key} - {user.Value}");
        }
        //Calsulate the number of users
        Console.WriteLine(dictionaryEx.Count);


        Console.WriteLine("_______________Working with HashSet<T>_______________");
        //Create HashSet
        HashSet<string> names = new HashSet<string>();

        names.Add("Anna");
        names.Add("John");
        //The second "Anna" was ignored because it was already in the set.
        names.Add("Anna");

        Console.WriteLine(names.Count); //Retuns 2

        
        HashSet<string> browsers = new HashSet<string>();

        bool firstResult = browsers.Add("Chrome");
        bool secondResult = browsers.Add("Chrome");

        Console.WriteLine(firstResult); //True
        Console.WriteLine(secondResult); //False

        //Task to go through a String and select only unique values
        string str = "aabcdruomdssss";
        HashSet<char> hash = new HashSet<char>();
        foreach (char c in str)
        {
            hash.Add(c);
        }
       foreach(char c in hash)
        {
             Console.WriteLine(c);
        }

         browsers.Add("Firefox");

         //Removing element from HashSet
         Console.WriteLine("______________________________");
         browsers.Remove("Chrome");
         Console.WriteLine(browsers.Contains("Chrome"));
         Console.WriteLine(browsers.Count);

        //Empty HashSet    
        Console.WriteLine("______________________________");
        HashSet<int> ids = new HashSet<int>();
        Console.WriteLine(ids.Count);
        Console.WriteLine(ids.Contains(10));

       // Console.WriteLine(getFibonachiNumberAtPosition(1));

       showFibonachiListTillPosition(20);
    }

    
    //Fibonachi
    static int getFibonachiNumberAtPosition(int position)
    {
        List<int> fibonachi = new List<int>();
        fibonachi.Add(1);
        fibonachi.Add(1);
        if (position <= 0)
        {
            throw new ArgumentException("Index was out of range");
        }
        for (int i = 2; i<position; i++)
        {
            fibonachi.Add(fibonachi[i-1] + fibonachi[i-2]);
        }
        return fibonachi[position-1];
    }

    static List<int> showFibonachiListTillPosition(int position)
    {
        List<int> fibonachi = new List<int>();
        fibonachi.Add(1);
        fibonachi.Add(1);
        if (position <= 0)
        {
            throw new ArgumentException("Index was out of range");
        }
        for (int i = 2; i<position; i++)
        {
            fibonachi.Add(fibonachi[i-1] + fibonachi[i-2]);
        }
          foreach (int p in fibonachi)
        {
            Console.WriteLine(p);
        }  
        return fibonachi;  
    }


    static string IsUserExistsMessage(List<string> userList, string userName)
    {
        if (userList.Contains(userName))
        {
            string result = $"User {userName} exists in the list";
            return result;
        }
        else
        {
            string resultNeg = $"User {userName} does not exists in the list";
            return resultNeg;
        }

    }

    static void SearchForContact(int key, Dictionary<int, string> dictionary)
    {
        bool foundEx = dictionary.TryGetValue(key, out string name);
        if (foundEx)
        {
            Console.WriteLine(name);
        }
        else
        {
            Console.WriteLine("Contact not found");
        }
    }
}
