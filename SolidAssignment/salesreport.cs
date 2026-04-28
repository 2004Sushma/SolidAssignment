namespace SolidAssignment
{
    public class Report
    {
        public virtual string GetContent()
        {
            return "Base Report";
        }
    }

    public class SalesReport : Report
    {
        public override string GetContent()
        {
            return "Sales Report";
        }
    }
}