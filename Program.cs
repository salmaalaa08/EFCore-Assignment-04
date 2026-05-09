using Microsoft.EntityFrameworkCore;
using EFCore04;
using var db = new AppDbContext();

db.Database.Migrate();

while (true)
{
    Console.Clear();

    Console.WriteLine("========================================");
    Console.WriteLine("       National Bank Management         ");
    Console.WriteLine("========================================");
    Console.WriteLine("1) Add New Customer");
    Console.WriteLine("2) Open New Account");
    Console.WriteLine("3) Update Account Status");
    Console.WriteLine("4) Remove Account From Customer");
    Console.WriteLine("5) List All Customers");
    Console.WriteLine("0) Exit");
    Console.WriteLine("----------------------------------------");

    Console.Write("Enter choice: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        PrintError("Invalid input.");
        Pause();
        continue;
    }

    switch (choice)
    {
        case 1:
            AddCustomer(db);
            break;

        case 2:
            OpenAccount(db);
            break;

        case 3:
            UpdateAccountStatus(db);
            break;

        case 4:
            RemoveAccountFromCustomer(db);
            break;

        case 5:
            ListCustomers(db);
            break;

        case 0:
            Console.WriteLine("\nGoodbye!");
            return;

        default:
            PrintError("Invalid choice.");
            break;
    }

    Pause();
}

static void AddCustomer(AppDbContext db)
{
    Console.WriteLine("\n--- Add New Customer ---");

    Console.Write("Full Name: ");
    string fullName = Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrWhiteSpace(fullName))
    {
        PrintError("Full name is required.");
        return;
    }

    Console.Write("National ID: ");
    string nationalId = Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrWhiteSpace(nationalId))
    {
        PrintError("National ID is required.");
        return;
    }

    if (db.Customers.Any(c => c.NationalId == nationalId))
    {
        PrintError("National ID already exists.");
        return;
    }

    Console.Write("Date Of Birth (yyyy-MM-dd): ");

    if (!DateTime.TryParse(Console.ReadLine(), out DateTime dob))
    {
        PrintError("Invalid date.");
        return;
    }

    Console.Write("Email: ");
    string email = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Phone Number: ");
    string phone = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Address: ");
    string address = Console.ReadLine()?.Trim() ?? "";

    Console.WriteLine("\nCustomer Type:");
    Console.WriteLine("1) Individual");
    Console.WriteLine("2) Business");

    Console.Write("Choice: ");

    if (!int.TryParse(Console.ReadLine(), out int typeChoice) ||
        typeChoice < 1 || typeChoice > 2)
    {
        PrintError("Invalid customer type.");
        return;
    }

    CustomerType customerType =
        typeChoice == 1
        ? CustomerType.Individual
        : CustomerType.Business;

    var customer = new Customer
    {
        FullName = fullName,
        NationalId = nationalId,
        DateOfBirth = dob,
        Email = email,
        PhoneNumber = phone,
        Address = address,
        CustomerType = customerType
    };

    db.Customers.Add(customer);
    db.SaveChanges();

    Console.ForegroundColor = ConsoleColor.Green;

    Console.WriteLine($"\nCustomer created successfully.");
    Console.WriteLine($"Customer ID: {customer.Id}");

    Console.ResetColor();
}

static void OpenAccount(AppDbContext db)
{
    Console.WriteLine("\n--- Open New Account ---");

    Console.Write("Account Number: ");
    string accountNumber = Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrWhiteSpace(accountNumber))
    {
        PrintError("Account number is required.");
        return;
    }

    if (db.Accounts.Any(a => a.AccountNumber == accountNumber))
    {
        PrintError("Account already exists.");
        return;
    }

    Console.WriteLine("\nAccount Type:");
    Console.WriteLine("1) Savings");
    Console.WriteLine("2) Current");
    Console.WriteLine("3) Business");

    Console.Write("Choice: ");

    if (!int.TryParse(Console.ReadLine(), out int typeChoice) ||
        typeChoice < 1 || typeChoice > 3)
    {
        PrintError("Invalid account type.");
        return;
    }

    AccountType accountType =
        typeChoice == 1 ? AccountType.Savings :
        typeChoice == 2 ? AccountType.Current :
        AccountType.Business;

    Console.Write("Branch Code: ");
    string branchCode = Console.ReadLine()?.Trim() ?? "";

    if (!db.Branches.Any(b => b.Code == branchCode))
    {
        PrintError("Branch not found.");
        return;
    }

    Console.Write("Customer ID: ");

    if (!int.TryParse(Console.ReadLine(), out int customerId))
    {
        PrintError("Invalid customer ID.");
        return;
    }

    if (!db.Customers.Any(c => c.Id == customerId))
    {
        PrintError("Customer not found.");
        return;
    }

    Console.WriteLine("\nOwnership Type:");
    Console.WriteLine("1) Primary");
    Console.WriteLine("2) CoHolder");

    Console.Write("Choice: ");

    if (!int.TryParse(Console.ReadLine(), out int ownershipChoice) ||
        ownershipChoice < 1 || ownershipChoice > 2)
    {
        PrintError("Invalid ownership type.");
        return;
    }

    OwnershipType ownershipType =
        ownershipChoice == 1
        ? OwnershipType.Primary
        : OwnershipType.CoHolder;

    var account = new Account
    {
        AccountNumber = accountNumber,
        AccountType = accountType,
        OpeningDate = DateTime.Now,
        CurrentBalance = 0,
        AccountStatus = AccountStatus.Active,
        BranchCode = branchCode
    };

    db.Accounts.Add(account);

    db.SaveChanges();

    var customerAccount = new CustomerAccount
    {
        CustomerId = customerId,
        AccountNumber = accountNumber,
        OwnershipType = ownershipType,
        OwnerShipStartDate = DateTime.Now,
        AccountStatus = AccountStatus.Active
    };

    db.CustomerAccounts.Add(customerAccount);

    db.SaveChanges();

    Console.ForegroundColor = ConsoleColor.Green;

    Console.WriteLine("\nAccount created successfully.");

    Console.ResetColor();
}

static void UpdateAccountStatus(AppDbContext db)
{
    Console.WriteLine("\n--- Update Account Status ---");

    Console.Write("Account Number: ");
    string accountNumber = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Customer ID: ");

    if (!int.TryParse(Console.ReadLine(), out int customerId))
    {
        PrintError("Invalid customer ID.");
        return;
    }

    var customerAccount = db.CustomerAccounts
        .Include(ca => ca.Account)
        .FirstOrDefault(ca =>
            ca.AccountNumber == accountNumber &&
            ca.CustomerId == customerId);

    if (customerAccount == null)
    {
        PrintError("Account relationship not found.");
        return;
    }

    Console.WriteLine("\nNew Status:");
    Console.WriteLine("1) Active");
    Console.WriteLine("2) Closed");

    Console.Write("Choice: ");

    if (!int.TryParse(Console.ReadLine(), out int statusChoice) ||
        statusChoice < 1 || statusChoice > 2)
    {
        PrintError("Invalid status.");
        return;
    }

    AccountStatus newStatus =
        statusChoice == 1
        ? AccountStatus.Active
        : AccountStatus.Closed;

    customerAccount.AccountStatus = newStatus;

    if (customerAccount.Account != null)
    {
        customerAccount.Account.AccountStatus = newStatus;
    }

    db.SaveChanges();

    Console.ForegroundColor = ConsoleColor.Green;

    Console.WriteLine("\nStatus updated successfully.");

    Console.ResetColor();
}

static void RemoveAccountFromCustomer(AppDbContext db)
{
    Console.WriteLine("\n--- Remove Account From Customer ---");

    Console.Write("Account Number: ");
    string accountNumber = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Customer ID: ");

    if (!int.TryParse(Console.ReadLine(), out int customerId))
    {
        PrintError("Invalid customer ID.");
        return;
    }

    var customerAccount = db.CustomerAccounts
        .FirstOrDefault(ca =>
            ca.AccountNumber == accountNumber &&
            ca.CustomerId == customerId);

    if (customerAccount == null)
    {
        PrintError("Relationship not found.");
        return;
    }

    db.CustomerAccounts.Remove(customerAccount);

    db.SaveChanges();

    bool hasOwners = db.CustomerAccounts
        .Any(ca => ca.AccountNumber == accountNumber);

    if (!hasOwners)
    {
        var account = db.Accounts.Find(accountNumber);

        if (account != null)
        {
            db.Accounts.Remove(account);
            db.SaveChanges();
        }
    }

    Console.ForegroundColor = ConsoleColor.Green;

    Console.WriteLine("\nAccount relationship removed successfully.");

    Console.ResetColor();
}

static void ListCustomers(AppDbContext db)
{
    Console.WriteLine("\n--- Customers List ---\n");

    var customers = db.Customers
        .Include(c => c.CustomerAccounts)
        .ThenInclude(ca => ca.Account)
        .ThenInclude(a => a!.Branch)
        .OrderBy(c => c.Id)
        .ToList();

    if (!customers.Any())
    {
        Console.WriteLine("No customers found.");
        return;
    }

    foreach (var customer in customers)
    {
        Console.WriteLine(
            $"#{customer.Id} - {customer.FullName} ({customer.CustomerType})");

        if (!customer.CustomerAccounts.Any())
        {
            Console.WriteLine("   No accounts.");
            continue;
        }

        foreach (var customerAccount in customer.CustomerAccounts)
        {
            if (customerAccount.Account == null)
                continue;

            Console.WriteLine(
                $"   {customerAccount.Account.AccountNumber} | " +
                $"{customerAccount.Account.AccountType} | " +
                $"Balance: {customerAccount.Account.CurrentBalance:F2} | " +
                $"{customerAccount.Account.AccountStatus} | " +
                $"{customerAccount.OwnershipType}");
        }

        Console.WriteLine();
    }
}

static void PrintError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;

    Console.WriteLine($"\nError: {message}");

    Console.ResetColor();
}

static void Pause()
{
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}