using ocp;
using srs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dip
{

    public class ReportService
    {
        private readonly IReportFormatter _formatter;

        public ReportService(IReportFormatter formatter)
        {
            _formatter = formatter;
        }

        public void CreateReport()
        {
            var report = "Raw Content";
            var formatted = _formatter.Format(report);
            Console.WriteLine(formatted);
        }
    }

}


