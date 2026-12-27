
namespace HomeWork2.AnalyzerArray
{
    internal class ArrayAnalyzer
    {
        public double AnalyzeArray(ref int maxNumber, out double avg, int[] arrayNumber)
        {
            int max = 0;
            int sum = 0;
            double average;
            // I could use Arra.Max() method instead of foreach, anyway

            if (arrayNumber.Length == 0)
            {
                max = 0;
                average = 0.0;
            }
            else
            {

                foreach (int number in arrayNumber)
                {
                    if (max < number)
                    {
                        max = number;
                    }
                    sum += number;
                }
            }
             average = sum / arrayNumber.Length;
            avg = average;
            maxNumber = max;
            return avg = arrayNumber.Average();
        }
    }
}
