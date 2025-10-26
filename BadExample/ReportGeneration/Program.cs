using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ReportGeneration.BadExample
{
    // BAD EXAMPLE: Violates Single Level of Abstraction Principle

    public class ReportItem
    {
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
    }

    public class ReportGenerator
    {
        // PROBLEM: This method mixes multiple abstraction levels
        // - High-level: Report generation concept
        // - Mid-level: Data iteration
        // - Low-level: String building and formatting
        // - Low-level: File system operations

        public void GenerateMonthlyReport(int month, int year)
        {
            Console.WriteLine($"Generating report for {month}/{year}...");

            // High-level: Get data
            var data = GetReportData(month, year);

            // Low-level: String building with specific formatting details
            var sb = new StringBuilder();
            sb.AppendLine("=================================");
            sb.AppendLine($"   Monthly Report - {month}/{year}");
            sb.AppendLine("=================================");
            sb.AppendLine();
            sb.AppendLine($"{"Date",-12} | {"Description",-30} | {"Amount",10}");
            sb.AppendLine(new string('-', 58));

            // Mid-level: Loop through data
            foreach (var item in data)
            {
                // Low-level: String formatting with padding and alignment
                string dateStr = item.Date.ToString("yyyy-MM-dd");
                string descStr = item.Description.Length > 30 
                    ? item.Description.Substring(0, 27) + "..." 
                    : item.Description.PadRight(30);
                string amountStr = "$" + item.Amount.ToString("0.00").PadLeft(9);

                sb.AppendLine($"{dateStr,-12} | {descStr} | {amountStr}");
            }

            // Mid-level: Calculate total
            sb.AppendLine(new string('-', 58));
            decimal total = 0;
            foreach (var item in data)
            {
                total += item.Amount;
            }
            sb.AppendLine($"{"Total:",-44} | $" + total.ToString("0.00").PadLeft(9));
            sb.AppendLine();

            // Low-level: File system operations with path construction
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string fileName = $"report_{month}_{year}.txt";
            string filePath = Path.Combine(desktopPath, fileName);

            try
            {
                File.WriteAllText(filePath, sb.ToString());
                Console.WriteLine($"Report saved to: {filePath}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error writing file: {ex.Message}");
            }

            // High-level: Notify completion
            Console.WriteLine("Report generated successfully");
        }

        private List<ReportItem> GetReportData(int month, int year)
        {
            // Simulate data retrieval
            return new List<ReportItem>
            {
                new ReportItem { Date = new DateTime(year, month, 5), Description = "Software License", Amount = 299.99m },
                new ReportItem { Date = new DateTime(year, month, 12), Description = "Cloud Hosting", Amount = 150.00m },
                new ReportItem { Date = new DateTime(year, month, 18), Description = "Development Tools", Amount = 89.99m },
                new ReportItem { Date = new DateTime(year, month, 25), Description = "API Services", Amount = 45.50m }
            };
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BAD EXAMPLE: Report Generation with Mixed Abstraction Levels ===\n");

            var generator = new ReportGenerator();
            generator.GenerateMonthlyReport(10, 2025);

            Console.WriteLine("\n❌ PROBLEMS WITH THIS CODE:");
            Console.WriteLine("  - GenerateMonthlyReport method is very long");
            Console.WriteLine("  - Mixes data retrieval, formatting, and file I/O");
            Console.WriteLine("  - String building details pollute the main method");
            Console.WriteLine("  - Difficult to change report format");
            Console.WriteLine("  - Can't test formatting without file operations");

            Console.WriteLine("\nPRESS ANY KEY TO EXIT...");
            Console.ReadKey();
        }
    }
}
