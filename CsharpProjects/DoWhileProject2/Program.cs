Console.WriteLine("Enter your role name (Administrator, Manager or User)");

string? input = Console.ReadLine();

while (input != null && input.Trim().ToLower() != "administrator" && input.Trim().ToLower() != "manager" && input.Trim().ToLower() != "user")
{
    Console.WriteLine($"The role name that you entered, \"{input}\" is not valid. Enter your role name (Administrator, Manager or User)");
    input = Console.ReadLine();
}

Console.WriteLine($"Your input ({input}) has been accepted.");