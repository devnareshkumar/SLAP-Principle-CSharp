# Bad Example: User Registration (Violates SLAP)

## Problem

The `RegisterUser` method violates SLAP by mixing:
- High-level user creation logic
- Low-level string validation details
- Low-level cryptographic operations
- Database persistence logic

## Issues

❌ **Too Long and Complex**: One method does everything

❌ **Hard to Test**: Can't test validation without hashing, can't test hashing without validation

❌ **Poor Reusability**: Password validation logic can't be reused elsewhere

❌ **Mixed Concerns**: Business logic polluted with crypto and database details

## How to Run

```bash
cd BadExample/UserRegistration
dotnet run
```

See the Good Example for the SLAP-compliant version.
