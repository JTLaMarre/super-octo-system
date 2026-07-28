Console.WriteLine("Opening spice cabinet...enter a comma seprated list of spices");

var spiceListInput = Console.ReadLine() ?? String.Empty;
// try catch in case of invalid input, but made nullable above so should at worst get an empty string. 

     var spiceList = spiceListInput.Split(',');

    List<Spice> spiceCabinet = new List<Spice>();
    // 
    foreach (var item in spiceList)
    {
        var spice = new Spice() { name = item };
        Console.WriteLine(spice.name);
        spiceCabinet.Add(spice);
    }

    Console.WriteLine("now what foods go with these spices?");

    foreach (var spice in spiceCabinet)
    {
        Console.WriteLine("write some foods that pair with " + spice.name+"\npress enter after each food item and press again enter when you're finished");
        
        while (true)
        {
            var food = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(food))
            {
                Console.WriteLine("Foods entered...");
                break;
            }
            else
            {
                spice.Foods.Add(food);
            }
        }
        foreach (var item in spice.Foods)
        {
            Console.WriteLine(spice.name + " pairs with  " +item);
        }
    }



Console.WriteLine("would you like any recipe suggestions? y/n?");

var suggestions = Console.ReadLine();

switch (suggestions)
{
    case "y":
    try
    {
        Console.WriteLine("yes");
        var matched = spiceCabinet[0].FoodMatch(spiceCabinet[1]);
        Console.WriteLine(spiceCabinet[0].name+" and "+spiceCabinet[1].name+" both pair with...");
        foreach (var item in matched)
        {
            Console.WriteLine(item+",");
        }
        Console.WriteLine("So try mixing some of these together.");
        
    }
    catch (System.Exception)
    {
        Console.WriteLine("you don't seem to have enough spices");
    }
    
    break;
    case "n":
    Console.WriteLine("I don't have much to suggest anyway.");
    break;
    default:
    Console.WriteLine("I guess not...");
    break;
}

