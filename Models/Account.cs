namespace EFCore04
{
    public enum AccountType { Savings, Current, Business }
    public enum AccountStatus{ Active, Closed }
    internal class Account
    {
        public string AccountNumber { get; set; } = default!;
        public decimal CurrentBalance { get; set; }
        public AccountType AccountType { get; set; } = default!;
        public DateTime OpeningDate { get; set; }

        public AccountStatus AccountStatus { get; set; }

        public string BranchCode { get; set; } = default!;
        public Branch? Branch { get; set; }

        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}