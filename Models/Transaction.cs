namespace EFCore04
{
    public enum TransactionType { Deposite, Withdrawal, Transfer, Payment }
    internal class Transaction
    {
        public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public Decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public string? Note { get; set; }

        public string AccountNumber { get; set; } = default!;
        public Account? Account { get; set; }
    }
}