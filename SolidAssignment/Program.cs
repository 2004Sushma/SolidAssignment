using System;

namespace SolidAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // SRP
            var generator = new ReportGenerator();
            var saver = new ReportSaver();
            var data = generator.GenerateReport();
            saver.Save(data);

            // OCP + DIP
            IReportFormatter formatter = new PdfFormatter();
            var service = new ReportService(formatter);
            service.ProcessReport("Report Data");

            // LSP
            Report report = new SalesReport();
            Console.WriteLine(report.GetContent());

            // ISP
            IPrintable printable = new SimpleReport();
            printable.Print();

            // Singleton
            var logger = Logger.GetInstance();
            logger.Log("Application Running");
        }
    }
}
