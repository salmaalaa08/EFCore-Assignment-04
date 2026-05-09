namespace EFCore04
{
    internal class Branch
    {
        public string Code { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;

        public Manager? Manager { get; set; }
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}