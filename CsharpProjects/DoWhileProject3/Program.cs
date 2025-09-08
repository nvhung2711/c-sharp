string[] myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices" };

for (int i = 0; i < myStrings.Length; i++)
{
    while (myStrings[i].IndexOf('.') != -1)
    {
        //Remove period
        int period = myStrings[i].IndexOf('.');
        myStrings[i] = myStrings[i].Remove(period, 1);
        //Print first part
        Console.WriteLine(myStrings[i].Substring(0, period));
        //Remove first part from the string
        myStrings[i] = myStrings[i].Substring(period).TrimStart();
    }
    //Print last part of the string when no periods are found
    Console.WriteLine(myStrings[i]);
}