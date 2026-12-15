[⬅️ Back to Write your first code](../README.md)

# 📝 04 - Add decision logic to your code

## ✏️ About
This module covers the fundamentals of boolean expressions, comparison operators, and decision statements (`if`, `else if`, and `else`).

## 🎯 Learning objectives
- Write code that evaluates conditions using `if`, `else if`, and `else` statements
- Create boolean expressions to evaluate a condition
- Combine boolean expressions using logical operators
- Nest code blocks within other code blocks

## 📌 Lessons
- [x] Unit 1 - Introduction
- [x] Unit 2 - Evaluate conditions with boolean expressions
- [x] Unit 3 - Control code flow with `if`, `else if`, and `else`
- [x] Unit 4 - Combine conditions with logical operators
- [x] Unit 5 - Exercise: Create a dice game
- [x] Unit 6 - Challenge: Display a subscription renewal message
- [x] Unit 7 - Knowledge check
- [x] Unit 8 - Summary

## 🧠 Key concepts

### Comparison operators & decision statements
Comparison operators (`==`, `!=`, `>`, `<`, `>=`, `<=`) evaluate values and return a `bool` (`true` or `false`), allowing `if`, `else if`, and `else` blocks to control code flow:

```csharp
int n = 10;

if (n > 10)
{
    Console.WriteLine("Large number!");
}
else if (n > 5)
{
    Console.WriteLine(\$"In this condition, {n} is a medium number.");
}
else
{
    Console.WriteLine("Small number!");
}
```

### Logical operators
Logical operators (`&&` for AND, `||` for OR, `!` for NOT) combine multiple boolean expressions into a single condition:

```csharp
int daysUntilExpiration = 5;
int discountPercentage = 0;

if (daysUntilExpiration <= 5 && daysUntilExpiration > 1)
{
    discountPercentage = 10;
    Console.WriteLine(\$"Your subscription expires in {daysUntilExpiration} days. Renew now and save {discountPercentage}%!");
}
else if (daysUntilExpiration == 1 || daysUntilExpiration == 0)
{
    Console.WriteLine("Your subscription is about to expire or has already expired!");
}
```

## 💻 Practice projects

| Project | Description | Status |
|---------|-------------|--------|
| [DiceGame](./projects/DiceGame/) | Exercise: Dice game | ✅ Done |
| [SubscriptionRenewal](./projects/SubscriptionRenewal/) | Challenge: Display a personalized message for subscription renewal | ✅ Done |

**Status legend:** ⏳ Not started · 🚧 In progress · ✅ Done

## 💡 Key takeaways
- **Order of conditions matters:** In an `if / else if / else` chain, C# executes only the **first** block that evaluates to `true` and skips the rest. Always place more specific conditions before broader ones.
- **Short-circuit evaluation:** With `&&` (AND) and `||` (OR), C# stops evaluating the rest of the expression as soon as the final boolean result is already guaranteed.
- **Single-line vs. code blocks:** Use curly braces `{}` consistently to define scope clearly and prevent logic bugs when nesting `if` statements.

## Resources
- 🔗 Module: [Add decision logic to your code](https://learn.microsoft.com/pt-br/training/modules/csharp-if-elseif-else/)
