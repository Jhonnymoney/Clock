public class Time
{
    public void CurrentTime()
    {
        Console.WriteLine($"Current time is {DateTime.Now} "); //Will output the current time right now
    }
    public void Countdown()
    // This is a method to do a countdown in seconds
    {
        Console.WriteLine("Write a number and it will start counting down in seconds.");
        if (int.TryParse(Console.ReadLine(), out var seconds))
        {
            Console.WriteLine($"Countdown will start to countdown from {seconds}.");
            for (int i = seconds; i >= 0; i--)
            {
                Console.Clear(); // Clears the console for each second
                Console.WriteLine($"{i}s");
                Thread.Sleep(1000); //will make the proccess "sleep" for 1000 milliseconds = 1 sec to not update the timer too fast.
            }
            Console.Clear();
            Console.WriteLine($"Done! Coundown ended at {DateTime.Now}");
        }
        else
        {
            Console.WriteLine("invalid input, only put in numbers.");
        }
        
        
    }
}