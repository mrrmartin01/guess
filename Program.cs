class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();
        int secretNumber = random.Next(1,51);

        int maxAttempts = 3;
        int attempts = 0;
        bool hasWon = false;

        Console.WriteLine("Aloha!, welcome to the dark-themed guessing world.");
        Console.WriteLine($"You have {maxAttempts} attempts to guess the right number. Start if you dare");

        while ( attempts < maxAttempts)
        {
            Console.WriteLine("Enter your guess: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int guess))
            {
                Console.WriteLine($"{guess} is not a valid number");
            continue;
            }

            if (guess < 1 || guess > 50)
            {
                Console.WriteLine("\nYour number should be between 1 and 50!");
                continue;
            }

            attempts++;

            if(guess == secretNumber)
            {
                hasWon = true;
                break;
            } else if(guess < secretNumber) {
                Console.WriteLine("\nYour guess is too low!");
            } else Console.WriteLine("\nGuess is too high");



            Console.WriteLine($"\nYou have {maxAttempts - attempts} attempts left!");
        }

        if (hasWon)
        {
            Console.WriteLine($"\nWell done, you were able to guess {secretNumber} in {attempts}! Not bad my loyal knight");
        } else
        {
            Console.WriteLine($"\nDamn! It's game over. The correct answer was {secretNumber}.");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}