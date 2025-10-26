# Bad Example: Order Processing (Violates SLAP)

## Problem

The `ProcessOrder` method violates the Single Level of Abstraction Principle by mixing:

1. **High-level business logic**: Order validation and notifications
2. **Low-level database operations**: Direct SQL commands, connection management
3. **Low-level email operations**: SMTP configuration, credential management

## Issues with This Code

❌ **Difficult to Read**: You must understand database protocols, SMTP configuration, and business rules all at once

❌ **Hard to Test**: You can't test business logic without a database and email server

❌ **Poor Maintainability**: Changing email provider requires modifying business logic

❌ **Tight Coupling**: Business logic is tightly coupled to infrastructure details

❌ **Cognitive Overload**: The reader must switch between abstraction levels constantly

## How to Run

```bash
cd BadExample/OrderProcessing
dotnet run
```

Note: This will fail without a proper database setup, which is part of the problem!

## What's Wrong?

Look at the `ProcessOrder` method. Notice how you need to understand:
- SQL syntax and ADO.NET
- SMTP protocols
- Business validation rules
- All in one method!

This is a clear violation of SLAP. See the Good Example for the corrected version.
