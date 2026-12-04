public class TemperatureReading
{
    public string City {get; private set;}

    public int Temperature {get; private set;}

    public TemperatureReading(string city, int temperature)
    {
        if (string.IsNullOrEmpty(city))
        {
             throw new ArgumentException("City is required");
        }

        if (temperature < -50 || temperature > 60)
        {
            throw new ArgumentException("Temperature should be in the range [-50; 60] grad");
        }
           
        City = city;
        Temperature = temperature;
    }

}