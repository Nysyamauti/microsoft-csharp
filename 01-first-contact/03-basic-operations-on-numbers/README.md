[⬅️ Back to Write your first code](../README.md)

# 📝 03 - Perform basic operations on numbers

## ✏️ About
Covers operators and techniques used to perform basic math operations on numeric data.

## 🎯 Learning objectives
- Perform mathematical operations on numeric values
- Observe implicit type conversion between strings and numeric values
- Temporarily convert one data type into another

## 📌 Lessons
- [x] Unit 1 - Introduction
- [x] Unit 2 - Work with numeric data types: declare variables with numeric types (`int`, `decimal`, `double`)
- [x] Unit 3 - Execute math operations: use basic operators for math calculations
- [x] Unit 4 - Convert data types: use conversion methods and casting for valid numeric inputs
- [x] Unit 5 - Exercise: Create a tip calculator
- [x] Unit 6 - Challenge - Convert Fahrenheit to Celsius
- [x] Unit 7 - Knowledge check
- [x] Unit 8 - Summary

## 🧠 Key concepts

### Numeric data types
There are different numeric data types suited for specific contexts:

```csharp
int score = 95; // Integer numbers (positive and negative)
decimal price = 19.99m; // High-precision decimals, recommended for money
double average = 87.5; // Floating-point numbers, recommended for general calculations
```

### Math operators
Operators used for basic arithmetic, remainders, and value updates:

```csharp
int sum = 7 + 5;          // Addition: 12
int difference = 7 - 5;   // Subtraction: 2
int product = 7 * 5;      // Multiplication: 35
decimal quotient = 7.0m / 5; // Division: 1.4
int remainder = 7 % 5;    // Modulus (remainder): 2

int counter = 1;
counter += 5; // Compound assignment: 6
counter++;    // Increment: 7
```

### Type conversion
Converting values between strings and numeric types, or casting between numeric types:

```csharp
// Explicit conversion using the Convert class
Console.Write("Enter your age: ");
string ageInput = Console.ReadLine();
int age = Convert.ToInt32(ageInput);
int nextYear = age + 1;
Console.WriteLine(\$"Next year you'll be {nextYear}");

// Casting to preserve decimal precision in integer division
int first = 7;
int second = 5;
decimal result = (decimal)first / (decimal)second; // 1.4
```

## 💻 Practice projects

| Project | Description | Status |
|---------|-------------|--------|
| [TipCalculator](./TipCalculator) | Exercise: Tip calculator | ✅ Done |
| [FahrenheitToCelsius](./FahrenheitToCelsius/) | Challenge: Convert Fahrenheit to Celsius | ✅ Done |

**Status legend:** ⏳ Not started · 🚧 In progress · ✅ Done

## 💡 Key takeaways
- **Integer division truncates decimals:** Dividing two `int` values discards the remainder; cast at least one operand to `decimal` or `double` to keep fractional results.
- **Operator `+` overloading:** Mixing a `string` and a number with `+` triggers implicit conversion to `string` (concatenation) unless math operations are grouped in parentheses.
- **Order of operations (PEMDAS):** C# evaluates parentheses first, followed by multiplication/division (left to right), and finally addition/subtraction (left to right).

## Resources
- 🔗 Module: [Perform basic operations on numbers](https://learn.microsoft.com/pt-br/training/modules/csharp-basic-operations/)
