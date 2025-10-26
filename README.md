# Single Level of Abstraction Principle (SLAP) in C#

This repository demonstrates the Single Level of Abstraction Principle through practical, real-world C# examples.

## What is SLAP?

The Single Level of Abstraction Principle states that all code within a method should operate at the same level of abstraction. This means you shouldn't mix high-level business logic with low-level implementation details in the same method.

## Repository Structure

```
SLAP-Principle-CSharp/
├── BadExample/
│   ├── OrderProcessing/
│   ├── UserRegistration/
│   └── ReportGeneration/
└── GoodExample/
    ├── OrderProcessing/
    ├── UserRegistration/
    └── ReportGeneration/
```

## Examples Included

1. **Order Processing System**: Shows how mixing database operations, business logic, and email sending violates SLAP
2. **User Registration Service**: Demonstrates the problem of mixing validation, password hashing, and data persistence
3. **Report Generation**: Illustrates how mixing data retrieval, formatting, and file I/O creates confusion

## Running the Examples

Each example folder contains a complete Console Application that you can run in Visual Studio or VS Code.

### Prerequisites
- .NET 6.0 or higher
- Visual Studio 2022 or VS Code with C# extension

### To Run
1. Navigate to any example folder
2. Open the `.csproj` file in Visual Studio or use `dotnet run` from the command line

## Key Takeaways

✅ **Single Level of Abstraction Benefits:**
- Improved code readability
- Easier testing
- Better maintainability
- Clear separation of concerns
- Reduced cognitive load

❌ **Problems with Mixed Abstractions:**
- Confusing code flow
- Difficult to test
- Hard to maintain
- Increased cognitive complexity
- Violation of Clean Code principles

## Learn More

Check out the accompanying C# Corner article for an in-depth explanation of SLAP and how to apply it in your projects.

## Author

**Naresh Kumar Katta**
- C# Corner Profile: [Your Profile Link]
- GitHub: [Your GitHub Link]

## License

This project is for educational purposes and is free to use and modify.
