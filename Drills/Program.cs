Console.WriteLine("Hello, Drills!");


//Exercise 1
Console.WriteLine("........Exercise 1........");
    int firstTotal = CalculatePrice(10, 5);
    int secondTotal = CalculatePrice(7, 10);

    PrintTotal(firstTotal);
    PrintTotal(secondTotal);

static int CalculatePrice(int price, int quantity)
{
    return price * quantity;
}

static void PrintTotal(int total)
{
    Console.WriteLine($"Total: {total}");
}

//Exercise 2
Console.WriteLine("........Exercise 2........");
List<string> browsers = new List<string>();

browsers.Add("Chrome");
browsers.Add("Firefox");
browsers.Add("Edge");
browsers.Add("Chrome");

browsers.Remove("Firefox");

foreach (string browser in browsers)
{
    Console.WriteLine(browser);
}

Console.WriteLine($"Count: {browsers.Count}");


//Exercise 3
Console.WriteLine("........Exercise 3........");

List<int> numbers = new List<int> { 2, 4, 5, 8, 10 };

List<int> result = numbers.Where(number => number >= 4).Select(number => number * 2).ToList();

foreach (int number in result)
{
    Console.WriteLine(number);
}

//Exercise 4
Console.WriteLine("........Exercise 4........");
Counter first = new Counter(5);
Counter second = new Counter(10);

first.Increase(); //6
first.Increase(); //7
second.Increase(); //11

Console.WriteLine(first); 
Console.WriteLine(second.Count); 

//Exercise 5
Console.WriteLine("........Exercise 5........");
List<string> testNames = new List<string>();

testNames.Add("LoginTest");
testNames.Add("CheckoutTest");
testNames.Add("SearchTest");

bool hasCheckoutTest = testNames.Contains("CheckoutTest");

Console.WriteLine(hasCheckoutTest); //true
Console.WriteLine(testNames.Count);

testNames.Add("DeleteTest");
Console.WriteLine(testNames.Count);

//Exercise 6 time
Console.WriteLine("........Exercise 6........");
List<int> responseTimes = new List<int> {120, 450, 300, 800, 200};

var slowTests = responseTimes.Where(time => time >= 300);
int slowTestCount = slowTests.Count();
 
bool hasVerySlowTest = responseTimes.Any(time => time > 700);

Console.WriteLine(slowTestCount);
Console.WriteLine(hasVerySlowTest);

//Exercise 7
Console.WriteLine("........Exercise 7........");
INotification notification = new EmailNotification();
notification.Send("Build completed");

//Exercise 8
Console.WriteLine("........Exercise 8........");
Dictionary<int, string> users = new Dictionary<int, string>
{
    {1, "Anna"},
    {2, "John"}
};

Console.WriteLine(users[1]); 
//Console.WriteLine(users[3]); // No 3
int key = 3;
bool found = users.TryGetValue(key, out string userName);

if (found == true)
{
    Console.WriteLine(userName);
}
else
{
    Console.WriteLine($"user with the Key {key} is not found");
}


//Exercise 9
Console.WriteLine("........Exercise 9........");
try
{
    int age = int.Parse("hello");
    Console.WriteLine(age);
}
catch (FormatException)
{
    Console.WriteLine("A problem occurred.");
}
finally
{
    Console.WriteLine("Finished.");
}

//Exercise 10
Console.WriteLine("........Exercise 10........");
string? username = null;
Console.WriteLine(username?.ToUpper()== null);
Console.WriteLine(username??"Fallback".ToUpper());

//Exercise 11
Console.WriteLine("........Exercise 11........");
List<TestResult> results = new List<TestResult>
{
    new TestResult("Login", true, 120),
    new TestResult("Search", false, 300),
    new TestResult("Checkout", true, 450),
    new TestResult("Profile", true, 200),
    new TestResult("Payment", false, 800),
    new TestResult("Logout", true, 100),
    new TestResult("Registration", true, 230),
   // new TestResult("Eight", false, 550)
};

var passedTests = results.Where(result => result.IsPassed == true);
Console.WriteLine(passedTests.Count());

var failedTests = results.Where(result => result.IsPassed == false);
Console.WriteLine(failedTests.Count());

int sumDuration = results.Sum(result => result.DurationMs);
Console.WriteLine($"Total duration of all tests were {sumDuration}");

int resCount = results.Count();
Console.WriteLine($"Total number of tests were {resCount}");

double averageDuration = sumDuration/(double)resCount;
Console.WriteLine($"Average duration of one test was {averageDuration}");


//Exercise 12
Console.WriteLine("........Exercise 12........");
List<string> records = new List<string>
{
    "Anna, 25",
    "John, hello",
    "Peter, 30",
    " ,22",
    "Maria, -5"
};

// foreach (string record in records)
// {
//     Console.WriteLine(record);
// };
List<string> result1 = new List<string>();
foreach (string record in records)
{
   string[] rec = record.Split(",");
   string name = rec[0].Replace(" ", "");
   string age = rec[1].Replace(" ", "");
//    Console.WriteLine($"{name} and {age}");

    if (!string.IsNullOrWhiteSpace(name))
    {
        //  Console.WriteLine(record);
         bool bo = int.TryParse(age, out int value);
         if (bo && value >= 0)
        {
            // Console.WriteLine($"{name}, {age}");
            result1.Add($"{name}, {age}");
        }
        else if (value < 0)
        {
            Console.WriteLine($"{name} has a negative age {age}");
        }
        else
        {
            Console.WriteLine($"{name} has an invalid age: {age}");
        }
    }
    else
    {
        Console.WriteLine($"Name is empty");
    }

};
Console.WriteLine("----Valid Records-----");
foreach (string reco in result1)
    {
        Console.WriteLine(reco);
    }

//Exercise 13
Console.WriteLine("........Exercise 13........");
void ValidateAge(int age)
{
    if (age <= 0)
    {
        throw new ArgumentException("Age must be positive.");
    }
}


foreach (string record in records)
{
    try
    {
        string[] parts = record.Split(',');

        string name = parts[0].Trim();
        string ageText = parts[1].Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.");
        }

        if (!int.TryParse(ageText, out int age))
        {
            throw new FormatException("Invalid age format.");
        }

        ValidateAge(age);

        Console.WriteLine($"{name}, {age}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Invalid record: {record} - {ex.Message}");
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Invalid record: {record} - {ex.Message}");
    }
}


