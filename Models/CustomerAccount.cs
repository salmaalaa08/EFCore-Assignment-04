namespace EFCore04
{
    public enum OwnershipType { Primary, CoHolder }
    internal class CustomerAccount
    {
        public int CustomerId { get; set; }
        public string AccountNumber { get; set; } = default!;

        public OwnershipType OwnershipType { get; set; }
        public DateTime OwnerShipStartDate { get; set; }
        public AccountStatus AccountStatus { get; set; }

        public Customer? Customer { get; set; }
        public Account? Account { get; set; }
    }
}