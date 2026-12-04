
class Program
{
    static async Task Main()
    {
        Console.WriteLine("Starting");

        //There will be approximately a two-second pause between the two messages.
        await Task.Delay(2000);

        Console.WriteLine("Finished");
    }
}
