[⬅️ Back to Write your first code](../README.md)

# 📝 02 - Store and retrieve data with variables

## ✏️ About
Covers literal values, variables and the main data types in C#.

## 🎯 Learning objectives
- Create literal values for five basic data types
- Declare and initialize variables
- Assign and retrieve values from variables
- Let the compiler determine the data type of a variable using `var`

## 📌 Lessons
- [x] Unit 1 - Introduction
- [x] Unit 2 - Work with literal values: a literal is a fixed value written directly in the code
- [x] Unit 3 - Declare and assign variables: declare a variable with an explicit type and assign a value with `=`
- [x] Unit 4 - Use the `var` keyword: `var` lets the compiler infer the type from the assigned value
- [x] Unit 5 - Exercise: work with literals and variables
- [x] Unit 6 - Knowledge check
- [x] Unit 7 - Summary

## 🧠 Key concepts
### Literal
A fixed value written directly in the code, such as `42`, `"hello"` or `true`.

### Explicit type
The type is written before the variable name, so C# knows what kind of value it can hold.

```csharp
string favoriteFood = "pizza";
int slicesEaten = 3;
bool isHungry = false;
```

### The `var` keyword
Lets the compiler infer the type from the assigned value. The variable keeps that type afterwards.

```csharp
var favoriteColor = "blue"; // inferred as string
```

### Reassigning a variable
A variable can receive a new value after it is declared. The new value replaces the previous one, and the type keyword is not repeated.

```csharp
slicesEaten = 5;
```

## 💻 Practice projects
| Project | Description | Status |
|---------|-------------|--------|
| [LiteralsAndVariables](./LiteralsAndVariable) |  Exercise: literals, `var` and reassignment | ✅ Done |

**Status legend:** ⏳ Not started · 🚧 In progress · ✅ Done

## 💡 Key takeaways
- ⚠️ **What was hard:** nothing major in this module

## Resources
- 🔗 Module: [Store and retrieve data with variables](https://learn.microsoft.com/pt-br/training/modules/csharp-literals-variables/)