

namespace HomeWork2.Statistic
{
    internal class Statistics
    {
        public void AnalyzeNumbers(int normalNumber, ref int refNumber, out int outNumber)
        {
            refNumber = 3;
            outNumber = normalNumber + refNumber;
            refNumber = refNumber * refNumber;
            Console.WriteLine($"normal number is: {normalNumber}");
        }
    }
}
