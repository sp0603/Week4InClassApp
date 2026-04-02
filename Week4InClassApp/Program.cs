Console.WriteLine("Hello! I'm going to help you with your quick - run grocery list!");
Console.WriteLine();
Console.WriteLine("How many items do you think you'll be needing for your next run?");

int numberOfItems = Convert.ToInt32(Console.ReadLine() ?? "0");

Console.WriteLine("Okay, please enter those items below");

string[] groceryItems = new string[numberOfItems];

for (int i = 0; i < numberOfItems; i++)
{
    string item = Console.ReadLine() ?? "";
    groceryItems[i] = item;
}

Console.WriteLine(" ");
Array.Sort(groceryItems);
foreach (string item in groceryItems)
{
    Console.WriteLine("--" + item);
}

switch (numberOfItems)
{
    case 1:
        Console.WriteLine("Wow really bare minimum.");
        break;
    case 2: 
        Console.WriteLine("Okay, you probably needed a snack");
        break;
    case 3:
        Console.WriteLine("You're making dinner tonight, aren't you?");
        break;
    case 4:
        Console.WriteLine("This is a pretty diverse list.");
        break;
    case 5:
        Console.WriteLine("Any more and you'll be filling up your pantry.");
        break;
    default:
        Console.WriteLine("You trying to feed an army?");
        break;
}
Console.WriteLine("\nThat's a good grocery list!");