namespace WaterBillGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int unitsConsumed;
            double meterCharge = 75;
            double charge = 0;
            double totalWaterBill;

            Console.WriteLine("Enter number of units consumed:");

            unitsConsumed = Convert.ToInt32(Console.ReadLine());

            if (unitsConsumed <= 100)
            {
                charge = unitsConsumed * 5;
            }

            else if (unitsConsumed <= 250)
            {
                charge = unitsConsumed * 10;
            }
            else
            {
                charge = unitsConsumed * 20;
            }

            totalWaterBill = charge + meterCharge;

            Console.WriteLine("Total Wate Bill = Rupees " + totalWaterBill);
        }
    }
}
