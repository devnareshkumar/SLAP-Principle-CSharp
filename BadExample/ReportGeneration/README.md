# Bad Example: Report Generation (Violates SLAP)

## Problem

The `GenerateMonthlyReport` method violates SLAP by mixing:
- Data retrieval
- String formatting details
- File I/O operations
- Business logic

## Issues

❌ **Too Long**: 50+ lines in one method

❌ **Mixed Concerns**: Data, formatting, and file operations in one place

❌ **Hard to Test**: Can't test formatting without file system

❌ **Poor Flexibility**: Changing output format requires modifying the entire method

## How to Run

```bash
cd BadExample/ReportGeneration
dotnet run
```

This will create a report file on your desktop, but notice how complex the code is!
