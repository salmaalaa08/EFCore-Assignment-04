namespace EFCore04
{
    public enum CustomerType { Individual, Business }
    internal class Customer
    {
        public int Id { get; set; }
        public string Address { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public CustomerType CustomerType { get; set; }
        public string NationalId { get; set; } = default!;

        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
    }
}