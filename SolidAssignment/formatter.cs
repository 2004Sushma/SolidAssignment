namespace SolidAssignment
{
    public class ReportService
    {
        private readonly IReportFormatter formatter;

        public ReportService(IReportFormatter formatter)
        {
            this.formatter = formatter;
        }

        public void ProcessReport(string data)
        {
            var result = formatter.Format(data);
            Console.WriteLine(result);
        }
    }
}