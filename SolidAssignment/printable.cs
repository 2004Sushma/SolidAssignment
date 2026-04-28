namespace SolidAssignment
{
    public interface IPrintable
    {
        void Print();
    }

    public interface IExportable
    {
        void Export();
    }

    public class SimpleReport : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing Report");
        }
    }
}
