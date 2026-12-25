namespace GN50_C_OOP03_PracticeTask;

// Practice Task - Payment System (OOP 03 practice sheet, image only).
// Each numbered requirement sits in a #region with the sheet's own text above it.

internal class Program
{
    #region Requirement 1
    // 1 The base type. A general PaymentMethod holds a Balance. Outside code can read it but never
    // assign to it - it changes only through operations like charging. So the setter is protected:
    // derived cards still need to update it.
    public abstract class PaymentMethod
    {
        protected PaymentMethod(decimal balance)
        {
            if (balance < 0) throw new ArgumentException("Opening balance cannot be negative.");
            Balance = balance;
        }

        public decimal Balance { get; protected set; }
    }
    #endregion

    #region Requirement 2
    // 2 The default behaviour. Every payment method has bool Charge(amount). By default it deducts
    // the amount and returns false if there is not enough money - leaving the balance untouched.
    // Mark it so derived types can replace it.
    public abstract class PaymentMethodCharge : PaymentMethod
    {
        protected PaymentMethodCharge(decimal balance) : base(balance) { }

        public virtual bool Charge(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Charge amount must be greater than zero.");
            if (Balance < amount) return false;
            Balance -= amount;
            return true;
        }
    }
    #endregion

    #region Requirement 3
    // 3 Debit Card. Behaves exactly like the default - the balance can never go below 0. Think about
    // whether it needs an override at all.
    // It does not: the inherited Charge already refuses anything the balance cannot cover, so
    // DebitCard adds nothing but its own constructor.
    public class DebitCard : PaymentMethodCharge
    {
        public DebitCard(decimal balance) : base(balance) { }
    }
    #endregion

    #region Requirement 4
    // 4 Credit Card. Has a credit limit, so the balance may go negative - but never past -limit. With
    // a limit of 300, a balance of -300 is allowed; -301 is not.
    public class CreditCard : PaymentMethodCharge
    {
        public CreditCard(decimal balance, decimal limit) : base(balance)
        {
            if (limit < 0) throw new ArgumentException("Credit limit cannot be negative.");
            Limit = limit;
        }

        public decimal Limit { get; }

        public override bool Charge(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Charge amount must be greater than zero.");
            if (Balance - amount < -Limit) return false;
            Balance -= amount;
            return true;
        }
    }
    #endregion

    #region Requirement 5
    // 5 ProcessPayment. A function that takes any payment method and an amount, then charges it -
    // without knowing which type it holds. Adding a new payment type later must not change this
    // function.
    public static bool ProcessPayment(PaymentMethodCharge method, decimal amount) => method.Charge(amount);
    #endregion

    #region Requirement 6
    // 6 Test it. A CreditCard with balance 500 and limit 300, charged 700. Then a DebitCard with
    // balance 500, charged 700. Print success or failure and the remaining balance for each.
    static void Main(string[] args)
    {
        var creditCard = new CreditCard(500m, 300m);
        var debitCard = new DebitCard(500m);

        Report("CreditCard", creditCard.Balance, creditCard.Limit, ProcessPayment(creditCard, 700m), creditCard.Balance);
        Report("DebitCard", debitCard.Balance, null, ProcessPayment(debitCard, 700m), debitCard.Balance);
    }

    static void Report(string name, decimal openingBalance, decimal? limit, bool succeeded, decimal remaining)
    {
        var limitText = limit is null ? "no credit limit" : $"limit {limit:N2}";
        Console.WriteLine($"{name} ({limitText}) - balance {openingBalance:N2}, charged 700.00");
        Console.WriteLine($"  result: {(succeeded ? "success" : "failure")}");
        Console.WriteLine($"  remaining balance: {remaining:N2}");
        Console.WriteLine();
    }
    #endregion

}
