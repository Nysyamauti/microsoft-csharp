[⬅️ Back to Write your first code](../README.md)

# 01 - Write your first C# code

## ✏️ About
This folder is dedicated to learning **basic syntax** with simple examples in C#.

## 🎯 Learning objectives
- Write your first lines of C# code
- Display messages in the console using `Console.WriteLine()` and `Console.Write()`
- Accept user input using `Console.ReadLine()`
- Combine text and variables using string concatenation and interpolation

## 📌 Lessons
- **[x] Unit 1 - Introduction**
- **[x] Unit 2 - Display console output:** `Console.Write()` keeps the cursor on the same line, `Console.WriteLine()` moves to the next
- **[x] Unit 3 - Accept user input:** `Console.ReadLine()` reads input and always returns a string
- **[x] Unit 4 - Manipulate strings:** combine text and variables using concatenation and interpolation
- **[x] Unit 5 - Exercise: create a personalized greeting**
- **[x] Unit 6 - Challenge: create a program with user interaction**
- **[x] Unit 7 - Knowledge check**
- **[x] Unit 8 - Summary**

## 🧠 Key concepts
### `Console.Write()`
Displays text and keeps the cursor on the same line.

```csharp
Console.Write("Hello");
Console.Write("world");
// Output: Hello world
```

### `Console.WriteLine()`
Displays text and moves the cursor to the next line.

```csharp
Console.WriteLine("Hello");
Console.WriteLine("world");
// Output:
// Hello
// world
```

### `Console.ReadLine()`
Reads the user's input and always returns a string, even if the user types a number.

```csharp
Console.Write("What is your name? ");
string userName = Console.ReadLine();
```

### String concatenation
Combines text and variables using the `+` operator.

```csharp
Console.Write("Hello" + userName + "!");
```

### String interpolation
Combines text and variables using `$"..."`, with variables inside `{}`.

```csharp
Console.Write($"Hello, {userName}!");
```

## 💻 Practice projects
| Project | Description | Status |
|---------|-------------|--------|
| [WelcomeMessage](./WelcomeMessage/) | Exercise: personalized greeting | ✅ Done |
| [UserInteraction](./UserInteraction/) | Challenge: user interaction greeting | ✅ Done |

**Status legend:** ⏳ Not started · 🚧 In progress · ✅ Done

## 💡 Key takeaways
- ⚠️ **What was hard:** remembering the exact C# syntax, such as the `;` at the end of statements and the capitalization of method names (`Console.WriteLine`, not `console.writeline`)
- 🔧 **How I solved it:** practicing with simple examples and reading the compiler error messages

## 📎 Resources
🔗 Module: [Write your first C# code](https://learn.microsoft.com/pt-br/training/modules/csharp-write-first/)