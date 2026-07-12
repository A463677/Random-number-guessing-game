using System;

class Program
{
    static void Main()
    {
        Random r = new Random();

        int targetNumber = r.Next(1, 100);
        int guess = 0;
        int attempts = 0;

        while (guess != targetNumber)
        {
            guess = int.Parse(Console.ReadLine());

            attempts++;

            if (guess < targetNumber)
            {
                Console.WriteLine("The number is lower than the target number");
            }
            else if (guess > targetNumber)
            {
                Console.WriteLine("The number is higher than the target number");
            }
        }

        Console.WriteLine("You guessed the number");
        Console.WriteLine("Attempts: " + attempts);

        Console.ReadKey();
    }
}