namespace MagicNumbers
{
    internal class Program
    {
        const double _discountRate = 0.1;
        const double _vatRate = 0.27;

        static void Main(string[] args)
        {
            BadCode();

            Console.WriteLine();

            GoodCode();
        }

        static void BadCode()
        {
            double netPrice = 1000;
            double grossPrice = netPrice * 1.27;
            double vat = netPrice * 0.27;
            double quantity = 3;

            double discount = netPrice * quantity * 0.1;
            double netTotal = netPrice * quantity * 0.9;
            double vatTotal = netPrice * quantity * 0.9 * 0.27;
            double grossTotal = grossPrice * quantity * 0.9;

            Console.WriteLine(netTotal);
            Console.WriteLine(vatTotal);
            Console.WriteLine(grossTotal);
        }

        static void GoodCode()
        {
            double netPrice = 1000;
            double vat = netPrice * _vatRate;
            double grossPrice = netPrice + vat;
            double quantity = 3;

            double discount = netPrice * quantity * _discountRate;
            double netTotal = netPrice * quantity - discount;
            double vatTotal = netTotal * _vatRate;
            double grossTotal = netTotal + vatTotal;

            Console.WriteLine(netTotal);
            Console.WriteLine(vatTotal);
            Console.WriteLine(grossTotal);
        }
    }
}
