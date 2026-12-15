// Create a dice game - using logic operators to score points

// Roll the dice - using Random class to generate random numbers
Random dice = new Random();

int roll1 = dice.Next(1, 7);
int roll2 = dice.Next(1, 7);
int roll3 = dice.Next(1, 7);
int total = roll1 + roll2 + roll3;

// Display the roll and total
Console.WriteLine($"Dice roll: {roll1} + {roll2} + {roll3} = {total}");

// Award a bonus for doubles or triples
if ((roll1 == roll2) || (roll1 == roll3) || (roll2 == roll3))
{
    if ((roll1 == roll2) && (roll1 == roll3))
    {
        total += 6;
        Console.WriteLine("You rolled triples! +6 bonus points!");
    }
    else
    {
        total += 2;
        Console.WriteLine("You rolled doubles! +2 bonus points!");
    }
}

// Display the final result
if (total >= 16)
{
    Console.WriteLine($"You win a new car!");
}
else if (total >= 10)
{
    Console.WriteLine($"You win a new laptop!");
}
else if (total == 7)
{
    Console.WriteLine($"You win a trip for two!");
}
else
{
    Console.WriteLine("You win a kitten!");
}