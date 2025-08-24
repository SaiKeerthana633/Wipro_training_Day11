using System;
using System.IO;
using Xunit;
using Moq;
using ocp;
using dip;
using lsp;
using isp;
using srs;

using SOLID_PRINCIPLE;

namespace SOLID_PRINCIPLE.Tests
{
    public class ReportTests
    {
        // SRP: Test ReportGenerator with a formatter
        public class ReportGeneratorTests
        {
            [Fact]
            public void GenerateReport_ShouldReturnReportContent()
            {
                var generator = new ReportGenerator();
                var result = generator.GenerateReport();
                Assert.Equal("Report Content", result);
            }
        }

        public class ReportSaverTests
        {
            [Fact]
            public void SaveReport_ShouldCreateFileWithContent()
            {
                string path = "test-report.txt";
                var saver = new ReportSaver();
                saver.SaveReport("Test", path);

                Assert.True(File.Exists(path));
                var content = File.ReadAllText(path);
                Assert.Equal("Test", content);

                File.Delete(path); // Cleanup
            }
        }


        // OCP: Test ExcelReportFormatter
        [Fact]
        public void PdfFormatter_ShouldFormatCorrectly()
        {
            IReportFormatter formatter = new PdfFormatter();
            var result = formatter.Format("Data");
            Assert.Equal("PDF: Data", result);
        }

        [Fact]
        public void ExcelFormatter_ShouldFormatCorrectly()
        {
            IReportFormatter formatter = new ExcelFormatter();
            var result = formatter.Format("Data");
            Assert.Equal("Excel: Data", result);
        }
        // LSP: Subclasses can substitute base class
        [Theory]
        [InlineData(typeof(SalesReport), "Sales Report")]
        [InlineData(typeof(InventoryReport), "Inventory Report")]
        public void DerivedReports_ShouldReturnExpectedContent(Type reportType, string expected)
        {
            var report = (Report)Activator.CreateInstance(reportType);
            var result = report.GetContent();
            Assert.Equal(expected, result);
        }

        // ISP: DetailedReport implements both interfaces
        [Fact]
        public void WriteAndRead_ShouldReturnCorrectContent()
        {
            string path = "temp.txt";
            var report = new FileReport();

            report.Write("Test Data");
            var content = report.Read();

            Assert.Equal("Test Data", content);

            File.Delete(path); // Cleanup
        }
        // DIP: Full test using Moq
        private class MockFormatter : IReportFormatter
        {
            public string Format(string content) => $"Mock: {content}";
        }

        [Fact]
        public void CreateReport_ShouldUseInjectedFormatter()
        {
            var service = new ReportService(new MockFormatter());
             var sw = new StringWriter();
            Console.SetOut(sw);

            service.CreateReport();

            var output = sw.ToString().Trim();
            Assert.Equal("Mock: Raw Content", output);
        }
    }
}

