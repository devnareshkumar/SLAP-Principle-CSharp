using System;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;

namespace OrderProcessing.BadExample
{
    // BAD EXAMPLE: Violates Single Level of Abstraction Principle
    // This class mixes high-level business logic with low-level implementation details

    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerEmail { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class OrderProcessor
    {
        // PROBLEM: This method operates at multiple levels of abstraction
        // - High-level: Business logic (validation, notifications)
        // - Low-level: Database operations (SQL commands, connections)
        // - Low-level: Email sending (SMTP configuration, credentials)

        public void ProcessOrder(Order order)
        {
            // High-level: Business validation
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            Console.WriteLine($"Processing order {order.OrderId}...");

            // Low-level: Direct database operations with connection strings
            using (var connection = new SqlConnection("Server=localhost;Database=OrderDB;User Id=sa;Password=Pass123"))
            {
                connection.Open();
                var command = new SqlCommand(
                    "INSERT INTO Orders (OrderId, CustomerId, TotalAmount) VALUES (@id, @customerId, @amount)", 
                    connection);
                command.Parameters.AddWithValue("@id", order.OrderId);
                command.Parameters.AddWithValue("@customerId", order.CustomerId);
                command.Parameters.AddWithValue("@amount", order.TotalAmount);
                command.ExecuteNonQuery();
            }

            // High-level: Business notification
            Console.WriteLine($"Order {order.OrderId} processed successfully");

            // Low-level: Email sending with SMTP details
            var smtp = new SmtpClient("smtp.company.com", 587);
            smtp.Credentials = new NetworkCredential("[email protected]", "password123");
            smtp.EnableSsl = true;
            var message = new MailMessage(
                "[email protected]", 
                order.CustomerEmail, 
                "Order Confirmation", 
                $"Your order {order.OrderId} has been placed successfully.");
            smtp.Send(message);

            Console.WriteLine("Order confirmation email sent");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BAD EXAMPLE: Order Processing with Mixed Abstraction Levels ===\n");

            var processor = new OrderProcessor();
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
