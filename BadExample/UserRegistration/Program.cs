using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace UserRegistration.BadExample
{
    // BAD EXAMPLE: Violates Single Level of Abstraction Principle

    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
    }

    public class UserRegistrationService
    {
        // PROBLEM: This method mixes multiple abstraction levels
        // - High-level: User creation concept
        // - Low-level: String validation details
        // - Low-level: Cryptographic operations
        // - Mid-level: Database simulation

        public void RegisterUser(string username, string email, string password)
        {
            Console.WriteLine($"Registering user: {username}...");

            // High-level validation concept
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required");

            // Low-level string manipulation and validation details
            if (password.Length < 8 || 
                !password.Any(char.IsUpper) || 
                !password.Any(char.IsLower) || 
                !password.Any(char.IsDigit) ||
                !password.Any(c => "!@#$%^&*".Contains(c)))
            {
                throw new ArgumentException("Password must be at least 8 characters with uppercase, lowercase, digit, and special character");
            }

            // Low-level email validation with regex-like logic
            if (!email.Contains("@") || !email.Contains(".") || email.IndexOf("@") > email.LastIndexOf("."))
            {
                throw new ArgumentException("Invalid email format");
            }

            // High-level user object creation
            var user = new User 
            { 
                UserId = new Random().Next(1000, 9999),
                Username = username, 
                Email = email 
            };

            // Low-level cryptographic hashing details
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000);
            byte[] hash = pbkdf2.GetBytes(20);

            user.PasswordHash = Convert.ToBase64String(hash);
            user.PasswordSalt = Convert.ToBase64String(salt);

            // Mid-level database simulation
            Console.WriteLine($"Saving user to database...");
            Console.WriteLine($"  UserId: {user.UserId}");
            Console.WriteLine($"  Username: {user.Username}");
            Console.WriteLine($"  Email: {user.Email}");
            Console.WriteLine($"  Password Hash Length: {user.PasswordHash.Length}");

            Console.WriteLine($"User {username} registered successfully!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BAD EXAMPLE: User Registration with Mixed Abstraction Levels ===\n");

            var service = new UserRegistrationService();

            try
            {
                service.RegisterUser("john_doe", "[email protected]", "SecurePass123!");

                Console.WriteLine("\n❌ PROBLEMS WITH THIS CODE:");
                Console.WriteLine("  - RegisterUser method is too long and complex");
                Console.WriteLine("  - Mixes high-level business logic with low-level crypto details");
                Console.WriteLine("  - Validation logic is scattered and hard to reuse");
                Console.WriteLine("  - Cryptographic details pollute business logic");
                Console.WriteLine("  - Difficult to test individual components");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPRESS ANY KEY TO EXIT...");
            Console.ReadKey();
        }
    }
}
