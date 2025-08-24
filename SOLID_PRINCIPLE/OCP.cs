using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ocp
{


    public interface IReportFormatter
    {
        string Format(string content);
    }

    public class PdfFormatter : IReportFormatter
    {
        public string Format(string content) => $"PDF: {content}";
    }

    public class ExcelFormatter : IReportFormatter
    {
        public string Format(string content) => $"Excel: {content}";
    }

}

