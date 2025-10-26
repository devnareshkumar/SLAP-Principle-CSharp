using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace UserRegistration.GoodExample
{
    // GOOD EXAMPLE: Follows Single Level of Abstraction Principle

    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
    }

    // Abstraction: User validation logic
    public interface IUserValidator
    {
        void ValidateUsername(string username);
        void ValidateEmail(string email);
        void ValidatePassword(string password);
    }

    // Abstraction: Password hashing logic
    public interface IPasswordHasher
    {
        string Hash(string password);
    }

    // Abstraction: User persistence
    public interface IUserRepository
    {
        void Add(User user);
    }

    // Main service operates at a single, high level of abstraction
    public class UserRegistrationService
    {
        private readonly IUserValidator _userValidator;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUserRepository _userRepository;

        public UserRegistrationService(
            IUserValidator userValidator,
            IPasswordHasher passwordHasher,
            IUserRepository userRepository)
        {
            _userValidator = userValidator;
            _passwordHasher = passwordHasher;
            _userRepository = userRepository;
        }

        // SOLUTION: This method operates at ONE level of abstraction
        public void RegisterUser(string username, string email, string password)
        {
            ValidateUserInput(username, email, password);
            var user = CreateUser(username, email, password);
            SaveUser(user);
        }

        // Each method is at the same conceptual level
        private void ValidateUserInput(string username, string email, string password)
        {
            _userValidator.ValidateUsername(username);
            _userValidator.ValidateEmail(email);
            _userValidator.ValidatePassword(password);
        }

        private User CreateUser(string username, string email, string password)
        {
            var hashedPassword = _passwordHasher.Hash(password);
            return new User 
            { 
                UserId = new Random().Next(1000, 9999),
                Username = username, 
                Email = email, 
                PasswordHash = hashedPassword 
            };
        }

        private void SaveUser(User user)
        {
            _userRepository.Add(user);
        }
    }

    // Implementation: Validation details hidden here
    public class UserValidator : IUserValidator
    {
        public void ValidateUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required");

            if (username.Length < 3)
                throw new ArgumentException("Username must be at least 3 characters");
        }

        public void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required");

            if (!email.Contains("@") || !email.Contains("."))
                throw new ArgumentException("Invalid email format");
        }

        public void ValidatePassword(string password)
        {
            if (password.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters");

            if (!password.Any(char.IsUpper))
                throw new ArgumentException("Password must contain uppercase letter");

            if (!password.Any(char.IsLower))
                throw new ArgumentException("Password must contain lowercase letter");

            if (!password.Any(char.IsDigit))
                throw new ArgumentException("Password must contain digit");

            if (!password.Any(c => "!@#$%^&*".Contains(c)))
                throw new ArgumentException("Password must contain special character");
        }
    }

    // Implementation: Crypto details hidden here
    public class Pbkdf2PasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            byte[] salt = GenerateSalt();
            byte[] hash = GenerateHash(password, salt);
            return Convert.ToBase64String(hash);
        }

        private byte[] GenerateSalt()
        {
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        private byte[] GenerateHash(string password, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000))
            {
                return pbkdf2.GetBytes(20);
            }
        }
    }

    // Implementation: Database details hidden here
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = new List<User>();

        public void Add(User user)
        {
            Console.WriteLine("[REPOSITORY] Saving user to database...");
            _users.Add(user);
            Console.WriteLine($"[REPOSITORY] User {user.Username} saved successfully");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== GOOD EXAMPLE: User Registration with Single Level of Abstraction ===\n");

            // Setup dependencies
            var validator = new UserValidator();
            var hasher = new Pbkdf2PasswordHasher();
            var repository = new InMemoryUserRepository();

            var service = new UserRegistrationService(validator, hasher, repository);

            try
            {
                Console.WriteLine("Registering user: john_doe");
                service.RegisterUser("john_doe", "[email protected]", "SecurePass123!");

                Console.WriteLine("\n✅ SUCCESS!");
                Console.WriteLine("\n=== BENEFITS OF SLAP ===");
                Console.WriteLine("✅ RegisterUser method is clean and readable");
                Console.WriteLine("✅ Each concern is separated and testable");
                Console.WriteLine("✅ Validation logic can be reused");
                Console.WriteLine("✅ Crypto details don't pollute business logic");
                Console.WriteLine("✅ Easy to swap implementations (e.g., different hasher)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error: {ex.Message}");
            }

            Console.WriteLine("\nPRESS ANY KEY TO EXIT...");
            Console.ReadKey();
        }
    }
}
