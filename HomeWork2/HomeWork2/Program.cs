using HomeWork2.School;
using HomeWork2.Banking;
namespace HomeWork2
{
    internal class Program
    {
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
            Console.ReadKey();

        }
    }
}
