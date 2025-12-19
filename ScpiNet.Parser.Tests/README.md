# SCPI.net.Tests

NUnit test suite for the SCPI.net library.

## Overview

This project contains comprehensive unit tests for the SCPI.net managed wrapper library, ensuring the P/Invoke interop works correctly and the API behaves as expected.

## Test Categories

### ScpiParserTests
Core functionality tests:
- Constructor and initialization
- Command input parsing
- Error handling
- Pattern matching
- Result methods
- IEEE 488.2 commands
- Dispose pattern

### ScpiParserParameterTests
Parameter reading and result sending tests:
- All parameter types (Int32, UInt32, Int64, UInt64, Float, Double, Bool)
- Mandatory vs optional parameters
- Positive and negative values
- All result methods

### ScpiParserEdgeCaseTests
Edge cases and boundary conditions:
- Constructor with various buffer sizes
- Long commands
- Special characters
- Multiple errors
- Extreme values (min/max)
- Case sensitivity
- Very long strings

## Running Tests

### Command Line
```bash
dotnet test SCPI.net.Tests.csproj
```

### Visual Studio
1. Open Test Explorer (Test > Test Explorer)
2. Click "Run All" or select specific tests

### Visual Studio Code
1. Install the .NET Core Test Explorer extension
2. Tests will appear in the Test Explorer sidebar
3. Click the play button to run tests

## Test Coverage

The test suite covers:
- ✅ Constructor overloads
- ✅ Parser initialization
- ✅ Command input
- ✅ Parameter reading (all types)
- ✅ Result sending (all types)
- ✅ Error handling
- ✅ Pattern matching
- ✅ IEEE 488.2 commands
- ✅ Resource disposal
- ✅ Edge cases and boundary conditions
- ✅ Null handling
- ✅ Exception handling

## Important Notes

**Note:** Many tests verify that methods don't throw exceptions rather than testing specific return values. This is because:
1. The native SCPI parser DLL must be available at runtime
2. The parser requires proper initialization with command tables and interfaces
3. Without a full SCPI context, we're primarily testing the P/Invoke layer and managed wrapper

## Dependencies

- NUnit 3.x
- NUnit3TestAdapter
- Microsoft.NET.Test.Sdk
- SCPI.net library
- scpi_parser.dll (native library)

## Adding New Tests

When adding new tests:
1. Follow the existing naming convention: `MethodName_Scenario_ExpectedBehavior`
2. Use the Arrange-Act-Assert pattern
3. Dispose of ScpiParser instances properly
4. Group related tests in the same test class
5. Add setup/teardown methods where appropriate

## Test Results

Tests are designed to be resilient and handle cases where the native DLL might not be fully functional without proper initialization. Most tests verify:
- No crashes or exceptions
- Proper resource cleanup
- API contract compliance
- Null safety
