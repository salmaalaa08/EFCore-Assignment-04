namespace EFCore04
{
    internal class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public DateTime HireDate { get; set; }

        public string BranchCode { get; set; } = default!;
        public Branch? Branch { get; set; }
    }
}