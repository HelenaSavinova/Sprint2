
public class TemperatureReadingService
{
    List<TemperatureReading> temperatureReadings = new List<TemperatureReading>();

    int invalidCounter = 0;

    public void ValidateAllRecords(List<string> rawList)
    {
         foreach (string tem in rawList)
         {
            string[] temp = tem.Split(",");
            string city = temp[0].Replace(" ", "");
            string temperature = temp[1].Replace(" ", "");
            bool tryParceTemperature = int.TryParse(temperature, out int value);
            if (tryParceTemperature) {
                try
                 {
                    TemperatureReading temperatureReading = new TemperatureReading(city, value);
                    temperatureReadings.Add(temperatureReading);
                 }
                 catch (ArgumentException)
                    {
                    Console.WriteLine($"Error when creating TemperatureReading for city {city} and temperature {value}");
                    invalidCounter++;
                    }   
            }   
            else
            {
                    Console.WriteLine($"Error when creating TemperatureReading for city {city} and temperature {temperature}");
                    invalidCounter++;
            }
         }
    }

       public void TemperatureReadingsListPrint()
    {
        foreach (TemperatureReading reading in temperatureReadings)
        {
            Console.WriteLine($"{reading.City}: {reading.Temperature} C");
        }
    }

    public double AverageTemperatureOutput()
    {
        double sum = 0;
          foreach (TemperatureReading reading in temperatureReadings)
        {
            int readTemp = reading.Temperature;
            sum = sum + readTemp;
        }
        return sum/temperatureReadings.Count;
    }

    public int ValidReadingsCount()
    {
        return temperatureReadings.Count;
    }

    public int InvalidCount()
    {
        return invalidCounter;
    }
}