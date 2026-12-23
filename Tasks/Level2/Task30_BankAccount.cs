using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task30_BankAccount : TaskBase
{
    public Task30_BankAccount() : base(
        "30. BankAccount + свой Exception",
        "Реализовать банковский счёт с собственным исключением.",
        "BankAccount с приватным балансом",
        "Deposit(decimal), Withdraw(decimal)",
        "InsufficientFundsException : Exception",
        "Withdraw бросает исключение, если сумма больше баланса")
    {
    }

    public override void Run()
    {
        BankAccount account = new BankAccount(1000m);
        account.Deposit(500m);
        Console.WriteLine($"Баланс после пополнения: {account.Balance:F2}");

        account.Withdraw(300m);
        Console.WriteLine($"Баланс после снятия 300: {account.Balance:F2}");

        try
        {
            account.Withdraw(5000m);
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}. Баланс: {account.Balance:F2}");
        }
    }

    private sealed class InsufficientFundsException : Exception
    {
        public InsufficientFundsException(string message) : base(message) { }
    }

    private sealed class BankAccount
    {
        private decimal _balance;
        public decimal Balance => _balance;

        public BankAccount(decimal initialBalance)
        {
            _balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            _balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }
            if (amount > _balance)
            {
                throw new InsufficientFundsException("Недостаточно средств");
            }
            _balance -= amount;
        }
    }
}
