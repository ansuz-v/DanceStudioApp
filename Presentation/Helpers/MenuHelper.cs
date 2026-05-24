namespace DanceStudioApp.Presentation.Helpers;

public static class MenuHelper
{
    public static T? SelectFromList<T>(List<T> items, string prompt)
    {
        if (items.Count == 0) return default;
        
        Console.WriteLine($"\n--- {prompt} ---");
        for (int i = 0; i < items.Count; i++)
            Console.WriteLine($"{i + 1}. {items[i]}");
        
        Console.Write("Select number: ");
        if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= items.Count)
            return items[choice - 1];
        
        return default;
    }
}