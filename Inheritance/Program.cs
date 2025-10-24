using Inheritance.Models;

string username;
string password;
string email;
bool isSuperAdmin;
string section;

do
{
    Console.Write("Enter username: ");
    username = Console.ReadLine();

} while (User.ValidateUsername(username) == false);

do
{
    Console.WriteLine("Enter password: ");
    password = Console.ReadLine();
} while (User.ValidatePassword(password) == false);


    Console.Write("Do you want to enter email? (y/n): ");
    string choice = Console.ReadLine().ToLower();
    if (choice == "y")
    {
        while (true)
        {
            Console.Write("Enter your email: ");
            email = Console.ReadLine();

            if (User.ValidateEmail(email))
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid email format, try again.");
            }
        }
    }
    else if (choice == "n")
    {
        email = "";
    }
    else
    {
        Console.WriteLine("Invalid choice, defaulting to no email.");
        email = "";
    };

while (true)
{
    Console.WriteLine("Are u Super Admin? (y/n)");
    string input = Console.ReadLine().ToLower().Trim();
    if (input == "y")
    {
        isSuperAdmin = true;
        break;
    }
    else if (input == "n")
    {
        isSuperAdmin = false;
        break;
    }
    else
    {
        Console.WriteLine("Invalid input. Please type true or false.");
    }
}

while (true)
{
    Console.Write("In which section u are? ");
    section = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(section))
    {
        break;
    }
    else {
        Console.WriteLine("section cannot be empty");
            
    };
}

Admin admin = new Admin(username, password, isSuperAdmin, section, email);

Console.WriteLine("\nAdmin created successfully!\n");
Console.WriteLine(admin.GetAdminInfo());
