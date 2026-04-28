namespace SolidAssignment
{
    public interface IReportFormatter
    {
        string Format(string data);
    }

    public class PdfFormatter : IReportFormatter
    {
        public string Format(string data) => "PDF: " + data;
    }

    public class ExcelFormatter : IReportFormatter
    {
        public string Format(string data) => "Excel: " + data;
    }
}