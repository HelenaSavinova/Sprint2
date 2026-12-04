Console.WriteLine("Hello, Temperature Reading!");

TemperatureReadingService service = new TemperatureReadingService();

List<string> rawString = new List<string>
{
    "Vienna,12",
    "Berlin,8",
    "London,abc",
    "Paris,25",
    "Madrid,75",
    ",15",
    "Prague,-3"
};

service.ValidateAllRecords(rawString);
service.TemperatureReadingsListPrint();

Console.WriteLine(service.AverageTemperatureOutput());
Console.WriteLine(service.ValidReadingsCount());
Console.WriteLine(rawString.Count - service.ValidReadingsCount());
Console.WriteLine(service.InvalidCount());