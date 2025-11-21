# MSFD Serialization Security App

.NET 9.0 Console Application demonstrating secure serialization patterns, data validation, and encryption techniques for the Microsoft Full Stack Developer certification.

## Quick Start

```bash
dotnet run
# Check console output for serialized JSON with encrypted password
```

## Features

✅ **Data Validation** - Required property validation with compile-time safety  
✅ **Password Encryption** - Base64 encoding for sensitive data protection  
✅ **SHA256 Hashing** - Cryptographic hash generation for data integrity  
✅ **Source Trust Validation** - Security checks for deserialization sources  
✅ **JSON Serialization** - Safe serialization with validation checks  
✅ **Educational Design** - Clear demonstration of security best practices  

**Tech Stack:** .NET 9.0 • C# • System.Text.Json • SHA256 • Required Properties • Data Security

## Security Patterns

| Pattern | Purpose | Implementation | Use Case |
|---------|---------|----------------|----------|
| Required Properties | Compile-time validation | `required` modifier | Prevent null data |
| Data Encryption | Protect sensitive data | Base64 encoding | Password storage |
| Hash Generation | Data integrity | SHA256 algorithm | Data verification |
| Trust Validation | Prevent untrusted sources | Boolean flag check | Secure deserialization |

## Security Validation Examples

### Valid Data Processing
```csharp
User user = new User {
    Name = "Daisy",
    Email = "daisy@MSFDexample.com", 
    Password = "SuperSecret777"
};
// ✓ Passes validation, gets encrypted and serialized
```

### Invalid Data Handling
```csharp
User user = new User {
    Name = "",  // Empty name
    Email = "daisy@MSFDexample.com",
    Password = "SuperSecret777"
};
// ✗ Output: "Invalid Data: Serialization aborted."
```

### Untrusted Source Protection
```csharp
DeserializeUserData(jsonData, false);
// ✗ Output: "Untrusted Source: Deserialization aborted."
```

## Sample Output

```json
Serialized JSON Data: 
{
  "Name": "Daisy",
  "Email": "daisy@MSFDexample.com",
  "Password": "U3VwZXJTZWNyZXQ3Nzc="
}
```

**Note**: Password is Base64 encoded for security (`SuperSecret777` → `U3VwZXJTZWNyZXQ3Nzc=`)

## Data Model

```csharp
public class User
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }

    public string GenerateHash() { /* SHA256 implementation */ }
    public void EncryptData() { /* Base64 encoding */ }
}
```

## Code Structure Demonstrated

```csharp
// Required properties with compile-time validation
public required string Name { get; set; }

// Data encryption before serialization
public void EncryptData()
{
    Password = Convert.ToBase64String(Encoding.UTF8.GetBytes(Password));
}

// Trust validation for secure deserialization
public static User DeserializeUserData(string jsonData, bool isTrustedSource)
{
    if (!isTrustedSource)
    {
        Console.WriteLine("Untrusted Source: Deserialization aborted.");
        return null;
    }
    return JsonSerializer.Deserialize<User>(jsonData);
}

// Input validation pipeline
if (string.IsNullOrWhiteSpace(user.Name) || 
    string.IsNullOrWhiteSpace(user.Email) || 
    string.IsNullOrWhiteSpace(user.Password))
{
    Console.WriteLine("Invalid Data: Serialization aborted.");
    return string.Empty;
}
```

## Learning Objectives

• **Serialization Security**: Understanding safe JSON serialization practices  
• **Data Validation**: Implementing compile-time and runtime validation  
• **Encryption Fundamentals**: Basic data protection techniques  
• **Trust Boundaries**: Validating data sources for security  
• **MSFD Certification**: Demonstrates .NET security competencies for Microsoft Full Stack Developer track  

## Project Structure

```
MSFD_SerializationSerurityApp/
├── Program.cs                    # Main application with User model and security logic
├── MSFD_SerializationSerurityApp.csproj    # Project configuration
├── MSFD_SerializationSerurityApp.sln       # Solution file
├── bin/                          # Compiled binaries
├── obj/                          # Build artifacts
└── README.md                     # This file
```

## Development Workflow

1. **Start the Application**: `dotnet run`
2. **Study Security Patterns**:
   • Observe required property validation
   • See Base64 password encoding  
   • Review trust validation logic
3. **Experiment with Security**:
   • Modify trust settings in code
   • Test with invalid/empty data
   • Compare encrypted vs plain text output

## Getting Started

1. Clone or download the project
2. Navigate to project directory: `cd MSFD_SerializationSerurityApp`
3. Restore dependencies: `dotnet restore`
4. Run the application: `dotnet run`
5. Study the security implementation:
   • Check console output for encrypted password
   • Review validation patterns in code
   • Experiment with different input scenarios

## Key Concepts Demonstrated

• **Defense in Depth**: Multiple validation layers for comprehensive protection  
• **Principle of Least Trust**: Validating data sources before processing  
• **Data Protection**: Encrypting sensitive information before serialization  
• **Type Safety**: Using compiler features to prevent runtime errors  
• **Validation First**: Checking data integrity before any processing  

---

.NET 9.0 Console Application built for the Microsoft Back-End Development course as part of the Full-Stack Certification track. This app demonstrates secure serialization development for data protection and validation - essential skills for full-stack software developers working with sensitive back-end information.