/*
Your solution must include either a do-while or while iteration.

Before the iteration block: your solution must use a Console.WriteLine() statement to prompt the user for an integer value between 5 and 10.

Inside the iteration block:
    Your solution must use a Console.ReadLine() statement to obtain input from the user.
    Your solution must ensure that the input is a valid representation of an integer.
    If the integer value isn't between 5 and 10, your code must use a Console.WriteLine() statement to prompt the user for an integer value between 5 and 10.
    Your solution must ensure that the integer value is between 5 and 10 before exiting the iteration.
*/

Console.WriteLine("Enter an integer value between 5 and 10");

int num = 0;
string? input = Console.ReadLine();
while (!Int32.TryParse(input, out num) || num < 5 || num > 10)
{
    if (!Int32.TryParse(input, out num))
    {
        Console.WriteLine("Sorry, you entered an invalid number, please try again");
    }
    else
    {
        Console.WriteLine($"You entered {num}. Please enter a number between 5 and 10.");
    }
    input = Console.ReadLine();
}

Console.WriteLine($"Your input value ({num}) has been accepted.");