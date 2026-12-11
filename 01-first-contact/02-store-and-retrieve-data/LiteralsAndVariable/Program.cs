// Declare variables using an explicit type
string gameTitle = "Minecraft";
int gameReleaseYear = 2011;
bool isGamePopular = true;

// Declare a variable using var
var gameGenre = "Sandbox";

// Display the values of your variables
Console.WriteLine($"Game Title: {gameTitle}");
Console.WriteLine($"Release Year: {gameReleaseYear}");
Console.WriteLine($"Is Popular: {isGamePopular}");
Console.WriteLine($"Genre: {gameGenre}");

// Reassign a variable to a new value
gameTitle = "Minecraft: Java Edition";
Console.WriteLine($"Updated Game Title: {gameTitle}");