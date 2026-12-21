[⬅️ Back to Create and run console apps](../README.md)

# 02 - Repeat actions with loops in C#

## 🎯 Learning objectives

- Repeat actions a specific number of times using the `for` loop
- Repeat actions while a condition remains true using the `while` loop
- Repeat actions at least once before checking a condition using the `do-while` loop
- Control loop execution using `break` and `continue`

## 📌 Lessons

- [x] Unit 1 - Introduction
- [x] Unit 2 - Choose between `for`, `while`, and `do-while` loops: understand basic loop use cases
- [x] Unit 3 - Control loop execution using `break` and `continue`: learn loop flow control
- [x] Unit 4 - Exercise: Create a number guessing game
- [x] Unit 5 - Knowledge check
- [x] Unit 6 - Summary

## 🧠 Key concepts

### Loops

Control structures used to repeat blocks of code. There are three primary loop statements:

| Statement | Description |
|---|---|
| `for` | Use when you know the exact number of iterations in advance |
| `while` | Use when the loop should run as long as a condition evaluates to `true` |
| `do-while` | Use when the code block must execute **at least once** before evaluating the condition |

### Loop control

Statements used to alter the normal flow inside a loop:

| Statement | Description |
|---|---|
| `break` | Terminates the loop immediately when a condition is met |
| `continue` | Skips the remaining code in the current iteration and jumps to the next one |

#### Examples

```csharp
// for loop example
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(\$"Number: {i}");
}
// Output:
// Number: 0
// Number: 1
// ...
// Number: 4
```

```csharp
// while + break example
int y = 3;

while (y > 0)
{
    Console.WriteLine(\$"Number: {y}");
    y--;

    if (y == 1)
    {
        Console.WriteLine("Enough.");
        break;
    }
}
// Output:
// Number: 3
// Number: 2
// Enough.
```

```csharp
// do-while loop example (variable declared outside the block for scope visibility)
int z;

do
{
    Console.Write("Enter a number (0 to exit): ");
    z = int.Parse(Console.ReadLine());
} while (z != 0);
```

## 💻 Practice projects

| # | Project | Description | Path | Status |
|---|---|---|---|---|
| 01 | **Number Guessing Game** | Exercise + Discovery: Number guessing game with input validation | [GuessNumber](./projects/GuessNumber/Program.cs) | ✅ Done |

**Status legend:** ⏳ Not started · 🚧 In progress · ✅ Done

## 💡 Key takeaways

- **Variable scope in `do-while`:** Variables used in the `while (...)` condition must be declared *outside* (before) the `do { }` block so they remain accessible when the condition is evaluated.
- **Preventing infinite loops:** Always ensure the loop condition can eventually become `false` (for example, by updating a counter or reading new user input inside the block).
- **Input validation:** `Console.ReadLine()` always returns a `string`; use `int.TryParse()` inside loops to safely handle invalid text inputs without crashing the program.

## 📎 Resources
- 🔗 Module: [Repeat actions with loops in C#](https://learn.microsoft.com/pt-br/training/modules/csharp-repeat-actions-loops/)
