namespace Clock;

class Program
{
    static void Main(string[] args)
    {
        Time time = new();
        Console.WriteLine("Do you want to know the current time? (type 1) \nDo you want a Timer (Type 2)");

        string? Input = Console.ReadLine();
        if (Input == "1")
        {
            time.CurrentTime();
        }
        else if (Input == "2")
        {
            time.Countdown();
        }
    }
}
