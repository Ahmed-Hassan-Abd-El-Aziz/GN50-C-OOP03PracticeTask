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

    static void Main(string[] args)
    {
    }
}
