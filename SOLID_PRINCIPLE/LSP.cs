using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lsp
{
    public abstract class Report
    {
        public abstract string GetContent();
    }

    public class SalesReport : Report
    {
        public override string GetContent() => "Sales Report";
    }

    public class InventoryReport : Report
    {
        public override string GetContent() => "Inventory Report";
    }


}
