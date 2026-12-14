namespace OOP_Session03
{
    public class PaymentMethod
    {
        public decimal Balance { get; protected set; }

        public PaymentMethod(decimal initialBalance)
        {
            Balance = initialBalance >= 0 ? initialBalance : 0m;
        }

        public virtual bool Charge(decimal amount)
        {
            if (amount <= 0 || amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }
    }
}
