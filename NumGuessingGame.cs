Random rand = new Random(); // Random number generator
int randomNumber = rand.Next(20) + 1;
int attempts = 0; // Number of attempts made by the user
bool hasGuessedCorrectly = false;

Console.WriteLine("Welcome to the Number Guessing Game!");
Console.WriteLine("I have selected a random number between 1 and 20.");

while (!hasGuessedCorrectly) // Main game loop
{
    Console.Write("Enter your guess: ");
    string input = Console.ReadLine();

    if (int.TryParse(input, out int userGuess)) // Validate input
    {
        attempts++;

        if (userGuess == randomNumber) // Check if the guess is correct
        {
            hasGuessedCorrectly = true;
            Console.WriteLine($"Congratulations! You've guessed the number in {attempts} attempts.");
        }
        else if (userGuess < randomNumber) // Check if the guess is too low
        {
            Console.WriteLine("Too low! Try again.");
        }
        else
        {
            Console.WriteLine("Too high! Try again."); // Check if the guess is too high
        }
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a number."); // Handle invalid input
    }
}
