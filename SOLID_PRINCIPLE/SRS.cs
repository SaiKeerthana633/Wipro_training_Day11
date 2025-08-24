using dip;
using lsp;
using ocp;
using isp;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace srs
{

    public class ReportGenerator
    {
        public string GenerateReport() => "Report Content";
    }

    public class ReportSaver
    {
        public void SaveReport(string reportContent, string filePath)
        {
            File.WriteAllText(filePath, reportContent);
        }
    }

class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SOLID Principle Demo ===");

            // SRP: Report Generation and Saving
            var generator = new ReportGenerator();
            var reportContent = generator.GenerateReport();

            var saver = new ReportSaver();
            saver.SaveReport(reportContent, "report.txt");
            Console.WriteLine("Report generated and saved.");

            // OCP: Formatter using abstraction
            IReportFormatter formatter = new PdfFormatter(); // or new ExcelFormatter()
            var formattedReport = formatter.Format(reportContent);
            Console.WriteLine("Formatted Report: " + formattedReport);

            // LSP: Using child classes in place of base
            Report salesReport = new SalesReport();
            Report inventoryReport = new InventoryReport();
            Console.WriteLine("Sales Report: " + salesReport.GetContent());
            Console.WriteLine("Inventory Report: " + inventoryReport.GetContent());

            // ISP: Interface segregation with readable/writable file
            FileReport fileReport = new FileReport();
            fileReport.Write("Some test data");
            Console.WriteLine("Read File: " + fileReport.Read());

            // DIP: ReportService depends on abstraction
            var reportService = new ReportService(new ExcelFormatter());
            reportService.CreateReport();

            Console.WriteLine("=== SOLID Principle Execution Complete ===");
        }
    }

}