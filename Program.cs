using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

public class Program
{
    // User data model with basic validation and encryption capabilities
    public class User
    {
        // User properties with required validation
        public required string Name {get; set;}

        public required string Email {get; set;}

        public required string Password {get; set;}

        // Generates SHA256 hash of user object string representation
        public string GenerateHash()
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                string dataToHash = ToString() ?? "";
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(dataToHash));
                return Convert.ToBase64String(hashBytes);
            }
        }

        // Encrypts password using Base64 encoding
        public void EncryptData()
        {
            Password = Convert.ToBase64String(Encoding.UTF8.GetBytes(Password));
        }

    }

    // Deserializes JSON data with source trust validation
    public static User DeserializeUserData(string jsonData, bool isTrustedSource)
    {
        if (!isTrustedSource)
        {
            Console.WriteLine("Untrusted Source: Deserialization aborted.");
            return null;
        }
        return JsonSerializer.Deserialize<User>(jsonData);

    }

    // Validates and serializes user data to JSON format
    public static string SerializeUserData(User user)
    {
        if 
        (
            string.IsNullOrWhiteSpace(user.Name) 
            || string.IsNullOrWhiteSpace(user.Email) 
            || string.IsNullOrWhiteSpace(user.Password)
        )

        {
            Console.WriteLine("Invalid Data: Serialization aborted.");
            return string.Empty;
        }

        user.EncryptData();

        string jsonString = JsonSerializer.Serialize(user);
        return jsonString;
    }

    // Application entry point - demonstrates serialization security
    public static void Main()
    {
        // Create sample user with test data
        User user = new User{
            Name= "Daisy",
            Email= "daisy@MSFDexample.com",
            Password = "SuperSecret777"
        };
    
        // Generate hash and serialize user data
        string generatedHash = user.GenerateHash();
        string serializedData = SerializeUserData(user);
        User deserializedData = DeserializeUserData(serializedData, true);
        
        // Output serialized JSON for verification
        Console.WriteLine("Serialized JSON Data: ");
        Console.WriteLine(serializedData);

    }
}
