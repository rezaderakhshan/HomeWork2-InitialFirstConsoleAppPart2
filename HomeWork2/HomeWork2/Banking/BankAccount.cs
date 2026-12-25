namespace HomeWork2.Banking
{
    public class BankAccount
    {
        private int _balance;

        public void Deposite(double amount)
        {
            if (amount > 0)
            {
                _balance += (int)amount;
            }
            else
            {
                Console.WriteLine("Invalid deposit amount!");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= _balance)
            {
                _balance -= (int)amount;
            }
            else
            {
                Console.WriteLine("Insufficient balance or invalid amount!");
            }
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Your balance is: {_balance}");
        }
    }
}