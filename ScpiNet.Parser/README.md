# SCPI.net

A .NET wrapper library for the SCPI (Standard Commands for Programmable Instruments) parser.

## Overview

SCPI.net provides a managed .NET interface to the native SCPI parser library through P/Invoke. This allows .NET applications to parse and handle SCPI commands easily.

## Features

- **Managed wrapper** - Clean, idiomatic C# interface
- **P/Invoke interop** - Efficient native library integration
- **Type-safe** - Strongly typed parameter and result methods
- **IDisposable** - Proper resource management
- **Full SCPI support** - Parse commands, read parameters, send results
- **Error handling** - Built-in error queue management
- **IEEE 488.2 commands** - Support for standard instrument commands

## Usage

### Basic Example

```csharp
using SCPI.Net;

// Create a parser instance
using (var parser = new ScpiParser("MyCompany", "Model123", "SN001", "1.0"))
{
    // Parse a SCPI command
    if (parser.Input("MEAS:VOLT? 10"))
    {
        // Read parameters
        if (parser.ParamInt32(out int channel))
        {
            // Process command...
            
            // Send result
            parser.ResultDouble(3.14159);
        }
    }
}
```

### Reading Parameters

```csharp
// Read different parameter types
parser.ParamInt32(out int intValue);
parser.ParamUInt32(out uint uintValue);
parser.ParamFloat(out float floatValue);
parser.ParamDouble(out double doubleValue);
parser.ParamBool(out bool boolValue);
```

### Sending Results

```csharp
// Send different result types
parser.ResultInt32(42);
parser.ResultDouble(3.14159);
parser.ResultText("OK");
parser.ResultBool(true);
```

### Error Handling

```csharp
// Push an error
parser.ErrorPush(-100); // Command error

// Check error count
int errorCount = parser.ErrorCount;

// Translate error code to message
string errorMsg = ScpiParser.ErrorTranslate(-100);
```

### IEEE 488.2 Commands

```csharp
// Execute standard commands
parser.CoreCls();  // Clear status
parser.CoreRst();  // Reset
parser.CoreIdnQ(); // Identification query
```

### Pattern Matching

```csharp
// Match SCPI command patterns
bool matches = ScpiParser.Match("MEAS:VOLT?", "MEAS:VOLT?");
```

## Dependencies

- Requires `scpi_parser.dll` to be available at runtime
- .NET 6.0 or later

## Project Structure

- **ScpiParser.cs** - Main wrapper class
- **ScpiNative.cs** - P/Invoke declarations for native functions

## Building

```bash
dotnet build SCPI.net.csproj
```

## License

This wrapper library follows the same BSD 2-Clause license as the underlying SCPI parser library.
