using HomeWork2.School;
using HomeWork2.Banking;
using HomeWork2.Statistic;
namespace HomeWork2
{
    internal class Program
    {

        static public void ShowMessage(string message) { Console.Write(message); }

        static public int GetValidNumber(string message)
        {
            int number;
            do
            {
                ShowMessage(message);

            } while (!int.TryParse(ReceiveNumber(), out number));
            return number;
        }

        static public string ReceiveNumber()
        {
            return Console.ReadLine() ?? "";
        }
        static void Main(string[] args)
        {

            Console.WriteLine("=============================================Home work 2.1 =============================================");

            Student reza = new Student("Reza Derakhshan", 26);
            reza.Introduce();

            Console.WriteLine("=============================================Home work 2.2 =============================================");
            BankAccount account = new BankAccount();
            account.Deposite(20);
            account.Withdraw(250);
            account.ShowBalance();

            Console.WriteLine("=============================================Home work 2.3 =============================================");


            int firstNumber = GetValidNumber("Enter valid first number: ");
            int secondNumber = GetValidNumber("Enter valid second number: ");
            int thirdNumber = GetValidNumber("Enter valid third number: ");

            Console.WriteLine($"{firstNumber}, {secondNumber}, {thirdNumber}");

            Statistics statistics = new Statistics();
            statistics.AnalyzeNumbers(firstNumber, ref secondNumber, out thirdNumber);

            Console.WriteLine($"changed numbers:  {firstNumber}, {secondNumber}, {thirdNumber}");


            Console.ReadKey();

        }
    }
}
