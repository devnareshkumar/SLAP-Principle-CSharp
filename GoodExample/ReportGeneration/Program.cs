using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ReportGeneration.GoodExample
{
    // GOOD EXAMPLE: Follows Single Level of Abstraction Principle

    public class ReportItem
    {
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
    }

    // Abstractions for each responsibility
    public interface IReportDataProvider
    {
        List<ReportItem> GetMonthlyData(int month, int year);
    }

    public interface IReportFormatter
    {
        string Format(List<ReportItem> data, int month, int year);
    }

    public interface IReportStorage
    {
        void Save(string content, int month, int year);
    }

    public interface ILogger
    {
        void LogInfo(string message);
    }

    // Main generator operates at a single, high level of abstraction
    public class ReportGenerator
    {
        private readonly IReportDataProvider _dataProvider;
        private readonly IReportFormatter _formatter;
        private readonly IReportStorage _storage;
        private readonly ILogger _logger;

        public ReportGenerator(
            IReportDataProvider dataProvider,
            IReportFormatter formatter,
            IReportStorage storage,
            ILogger logger)
        {
            _dataProvider = dataProvider;
            _formatter = formatter;
            _storage = storage;
            _logger = logger;
        }

        // SOLUTION: This method operates at ONE level of abstraction
        public void GenerateMonthlyReport(int month, int year)
        {
            var data = FetchReportData(month, year);
            var formattedReport = FormatReport(data, month, year);
            SaveReport(formattedReport, month, year);
            LogReportGeneration(month, year);
        }

        // Each method is at the same conceptual level
        private List<ReportItem> FetchReportData(int month, int year)
        {
            return _dataProvider.GetMonthlyData(month, year);
        }

        private string FormatReport(List<ReportItem> data, int month, int year)
        {
            return _formatter.Format(data, month, year);
        }

        private void SaveReport(string report, int month, int year)
        {
            _storage.Save(report, month, year);
        }

        private void LogReportGeneration(int month, int year)
        {
            _logger.LogInfo($"Report for {month}/{year} generated successfully");
        }
    }

    // Implementation: Data retrieval details hidden here
    public class MonthlyReportDataProvider : IReportDataProvider
    {
        public List<ReportItem> GetMonthlyData(int month, int year)
        {
            Console.WriteLine($"[DATA PROVIDER] Fetching data for {month}/{year}...");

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

    // Implementation: Formatting details hidden here
    public class TextReportFormatter : IReportFormatter
    {
        public string Format(List<ReportItem> data, int month, int year)
        {
            Console.WriteLine("[FORMATTER] Formatting report...");

            var sb = new StringBuilder();
            AppendHeader(sb, month, year);
            AppendColumnHeaders(sb);
            AppendDataRows(sb, data);
            AppendTotal(sb, data);

            return sb.ToString();
        }

        private void AppendHeader(StringBuilder sb, int month, int year)
        {
            sb.AppendLine("=================================");
            sb.AppendLine($"   Monthly Report - {month}/{year}");
            sb.AppendLine("=================================");
            sb.AppendLine();
        }

        private void AppendColumnHeaders(StringBuilder sb)
        {
            sb.AppendLine($"{"Date",-12} | {"Description",-30} | {"Amount",10}");
            sb.AppendLine(new string('-', 58));
        }

        private void AppendDataRows(StringBuilder sb, List<ReportItem> data)
        {
            foreach (var item in data)
            {
                string dateStr = item.Date.ToString("yyyy-MM-dd");
                string descStr = TruncateDescription(item.Description, 30);
                string amountStr = FormatAmount(item.Amount);

                sb.AppendLine($"{dateStr,-12} | {descStr} | {amountStr}");
            }
        }

        private void AppendTotal(StringBuilder sb, List<ReportItem> data)
        {
            sb.AppendLine(new string('-', 58));
            decimal total = data.Sum(x => x.Amount);
            sb.AppendLine($"{"Total:",-44} | {FormatAmount(total)}");
            sb.AppendLine();
        }

        private string TruncateDescription(string description, int maxLength)
        {
            if (description.Length > maxLength)
                return description.Substring(0, maxLength - 3) + "...";

            return description.PadRight(maxLength);
        }

        private string FormatAmount(decimal amount)
        {
            return "$" + amount.ToString("0.00").PadLeft(9);
        }
    }

    // Implementation: File storage details hidden here
    public class FileReportStorage : IReportStorage
    {
        public void Save(string content, int month, int year)
        {
            Console.WriteLine("[STORAGE] Saving report to file...");

            string filePath = BuildFilePath(month, year);
            WriteToFile(filePath, content);

            Console.WriteLine($"[STORAGE] Report saved to: {filePath}");
        }

        private string BuildFilePath(int month, int year)
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string fileName = $"report_{month}_{year}.txt";
            return Path.Combine(desktopPath, fileName);
        }

        private void WriteToFile(string filePath, string content)
        {
            try
            {
                File.WriteAllText(filePath, content);
            }
            catch (IOException ex)
            {
                throw new InvalidOperationException($"Failed to write report file: {ex.Message}", ex);
            }
        }
    }

    // Implementation: Logging details hidden here
    public class ConsoleLogger : ILogger
    {
        public void LogInfo(string message)
        {
            Console.WriteLine($"[INFO] {message}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== GOOD EXAMPLE: Report Generation with Single Level of Abstraction ===\n");

            // Setup dependencies
            var dataProvider = new MonthlyReportDataProvider();
            var formatter = new TextReportFormatter();
            var storage = new FileReportStorage();
            var logger = new ConsoleLogger();

            var generator = new ReportGenerator(dataProvider, formatter, storage, logger);

            try
            {
                generator.GenerateMonthlyReport(10, 2025);

                Console.WriteLine("\n✅ SUCCESS!");
                Console.WriteLine("\n=== BENEFITS OF SLAP ===");
                Console.WriteLine("✅ GenerateMonthlyReport is clean and readable");
                Console.WriteLine("✅ Each responsibility is separated and testable");
                Console.WriteLine("✅ Easy to change output format (swap formatter)");
                Console.WriteLine("✅ Can test formatting without file operations");
                Console.WriteLine("✅ Storage mechanism is pluggable (file, database, cloud)");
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
