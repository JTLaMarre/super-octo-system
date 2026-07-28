public class Spice
{
    public required string name;

    //List of foods that use the spice Auto-initialize the property to avoid NullReferenceException
    public List<string> Foods { get; set; } = new List<string>();

    public List<string> FoodMatch(Spice spiceToMatch)
    {
        var matchedFoods = new List<string>();
        foreach (var food in Foods)
        {
            foreach (var item in spiceToMatch.Foods)
            {
                if (food==item)
                {
                    matchedFoods.Add(item);
                }
            }
        }
        return matchedFoods;
    }
  
}