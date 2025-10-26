using System;

namespace OrderProcessing.GoodExample
{
    // GOOD EXAMPLE: Follows Single Level of Abstraction Principle
    // Each method operates at a consistent level of abstraction

    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerEmail { get; set; }
        public decimal TotalAmount { get; set; }
    }

    // Interface abstractions hide low-level details
    public interface IOrderRepository
    {
        void Save(Order order);
    }

    public interface INotificationService
    {
        void SendOrderConfirmation(Order order);
    }

    public interface ILogger
    {
        void LogInfo(string message);
    }

    // Main processor operates at a single, high abstraction level
    public class OrderProcessor
    {
        private readonly IOrderRepository _orderRepository;
        private readonly INotificationService _notificationService;
        private readonly ILogger _logger;

        public OrderProcessor(
            IOrderRepository orderRepository, 
            INotificationService notificationService,
            ILogger logger)
        {
            _orderRepository = orderRepository;
            _notificationService = notificationService;
            _logger = logger;
        }

        // SOLUTION: This method operates at ONE level of abstraction
        // All method calls are at the same conceptual level
        public void ProcessOrder(Order order)
        {
            ValidateOrder(order);
            SaveOrder(order);
            LogOrderProcessed(order);
            NotifyCustomer(order);
        }

        // Each private method handles one concern at the same level
        private void ValidateOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));
        }

        private void SaveOrder(Order order)
        {
            _orderRepository.Save(order);
        }

        private void LogOrderProcessed(Order order)
        {
            _logger.LogInfo($"Order {order.OrderId} processed successfully");
        }

        private void NotifyCustomer(Order order)
        {
            _notificationService.SendOrderConfirmation(order);
        }
    }

    // Implementation details hidden in separate classes
    public class ConsoleLogger : ILogger
    {
        public void LogInfo(string message)
        {
            Console.WriteLine($"[INFO] {message}");
        }
    }

    public class InMemoryOrderRepository : IOrderRepository
    {
        public void Save(Order order)
        {
            // Low-level database details are encapsulated here
            Console.WriteLine($"[REPOSITORY] Saving order {order.OrderId} to database...");
            // In real scenario: Database operations would go here
            Console.WriteLine($"[REPOSITORY] Order {order.OrderId} saved successfully");
        }
    }

    public class EmailNotificationService : INotificationService
    {
        public void SendOrderConfirmation(Order order)
        {
            // Low-level email details are encapsulated here
            Console.WriteLine($"[NOTIFICATION] Sending confirmation email to {order.CustomerEmail}...");
            // In real scenario: SMTP operations would go here
            Console.WriteLine($"[NOTIFICATION] Confirmation email sent successfully");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== GOOD EXAMPLE: Order Processing with Single Level of Abstraction ===\n");

            // Dependency injection sets up the abstractions
            var logger = new ConsoleLogger();
            var repository = new InMemoryOrderRepository();
            var notificationService = new EmailNotificationService();

            var processor = new OrderProcessor(repository, notificationService, logger);

            var order = new Order
            {
                OrderId = 1001,
                CustomerId = 500,
                CustomerEmail = "[email protected]",
                TotalAmount = 299.99m
            };

            try
            {
                processor.ProcessOrder(order);
                Console.WriteLine("\n✅ Order processed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error: {ex.Message}");
            }

            Console.WriteLine("\n=== BENEFITS OF SLAP ===");
            Console.WriteLine("✅ ProcessOrder method is easy to read");
            Console.WriteLine("✅ Each method has a single, clear purpose");
            Console.WriteLine("✅ Testing is simple (mock the interfaces)");
            Console.WriteLine("✅ Changes to email or database don't affect business logic");
            Console.WriteLine("✅ Cognitive load is minimal");

            Console.WriteLine("\nPRESS ANY KEY TO EXIT...");
            Console.ReadKey();
        }
    }
}
