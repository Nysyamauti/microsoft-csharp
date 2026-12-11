// Collect the bill amount and tip percentage
//decimal billAmount = 100.0m;
//decimal tipPercentage = 10.0m;

// Collect the bill and tip from the user
Console.WriteLine("Enter your bill details:\n");
Console.Write("Bill Amount: ");
decimal billAmount = Convert.ToDecimal(Console.ReadLine());
Console.Write("Tip percentage: ");
decimal tipPercentage = Convert.ToDecimal(Console.ReadLine());

// Display the entered values
Console.WriteLine($"Bill details:");
Console.WriteLine($"    Bill Amount:    ${billAmount}");
Console.WriteLine($"    Tip percentage: {tipPercentage}%");

// Calculate the tip and total
decimal tipAmount = billAmount * tipPercentage / 100;
decimal totalAmount = billAmount + tipAmount;

// Display the results
Console.WriteLine($"Tip Amount: ${tipAmount}");
Console.WriteLine($"Total Amount: ${totalAmount}");