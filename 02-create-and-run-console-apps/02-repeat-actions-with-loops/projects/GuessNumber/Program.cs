// Set up the game
 Random random = new Random();
 int secretNumber = random.Next(1, 11);
 int maxGuesses = 5;
 int guessCount = 0;
 bool hasWon = false;

 Console.WriteLine("I'm thinking of a number between 1 and 10.");
 Console.WriteLine($"You have {maxGuesses} guesses. Good luck!");

 // Ask the player to guess
 while (guessCount < maxGuesses)
 {
    guessCount++;
    Console.Write($"\nGuess #{guessCount}: ");
    string guess = Console.ReadLine() ?? string.Empty;

    // Add variable conditional - verify if guess is an int or string
    if (int.TryParse(guess, out int guessing))
    {
        // Check the guess and give feedback
        if (guessing == secretNumber)
        {
            Console.WriteLine($"Correct! You got it in {guessCount} guesses.");
            hasWon = true;
            break;
        }
        else if (guessing < secretNumber)
        {
            Console.WriteLine("Too low.");
        }
        else
        {
            Console.WriteLine("Too high.");
        }
    }
    else
    {
        Console.WriteLine("This is not a number!");
        continue;
    }
 }

 // Announce the result
 if (!hasWon)
 {
     Console.WriteLine($"\nOut of guesses! The number was {secretNumber}.");
 }
