using System.Text;

namespace RecipeBook;

// Карточка рецепта: название, продукты и время готовки в минутах
public record Recipe(string Name, List<string> Ingredients, int Time);

public static class Program
{
    // Стопка рецептов (аналог списка recipes из Python)
    private static readonly List<Recipe> Recipes = new()
    {
        new Recipe("Омлет", new List<string> { "яйца", "молоко", "соль" }, 10),
        new Recipe("Овощной салат", new List<string> { "помидоры", "огурцы", "масло" }, 15),
        new Recipe("Паста с сыром", new List<string> { "макароны", "сыр", "сливки" }, 20),
    };

    // Точка входа: главное меню (аналог main)
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - показать все рецепты");
            Console.WriteLine("2 - найти рецепт по продукту");
            Console.WriteLine("3 - добавить рецепт");
            Console.WriteLine("0 - выход");

            Console.Write("Выбери пункт: ");
            string? choice = Console.ReadLine();
            if (choice is null) return; // конец ввода (например, Ctrl+Z / Ctrl+D)

            switch (choice)
            {
                case "1":
                    ShowAll();
                    break;
                case "2":
                    Search();
                    break;
                case "3":
                    Add();
                    break;
                case "0":
                    Console.WriteLine("Пока");
                    return;
                default:
                    Console.WriteLine("Такого пункта нет");
                    break;
            }
        }
    }

    // Показывает все рецепты по порядку с номером, названием и временем (аналог show_all)
    private static void ShowAll()
    {
        if (Recipes.Count == 0)
        {
            Console.WriteLine("Книга пустая");
            return;
        }

        int number = 1;
        foreach (Recipe recipe in Recipes)
        {
            Console.WriteLine($"{number}. {recipe.Name} - {recipe.Time} мин");
            number++;
        }
    }

    // Ищет рецепты, в которых есть введённый продукт (аналог search)
    private static void Search()
    {
        Console.Write("Какой продукт ищем? ");
        string product = (Console.ReadLine() ?? "").ToLower();

        bool foundAny = false;
        foreach (Recipe recipe in Recipes)
        {
            // Совпадение, если введённый текст входит в название продукта (без учёта регистра)
            bool hasProduct = recipe.Ingredients.Any(item => item.ToLower().Contains(product));

            if (hasProduct)
            {
                foundAny = true;
                Console.WriteLine(recipe.Name);
                Console.WriteLine("Продукты:");
                foreach (string item in recipe.Ingredients)
                {
                    Console.WriteLine("  " + item);
                }
            }
        }

        if (!foundAny)
        {
            Console.WriteLine("Ничего не нашлось");
        }
    }

    // Спрашивает название, продукты и время, затем добавляет рецепт в стопку (аналог add)
    private static void Add()
    {
        Console.Write("Название блюда: ");
        string name = Console.ReadLine() ?? "";
        if (name == "")
        {
            Console.WriteLine("Название пустое, рецепт не сохранён");
            return;
        }

        Console.Write("Продукты через запятую: ");
        string text = Console.ReadLine() ?? "";
        List<string> ingredients = text.Split(',')
                                       .Select(item => item.Trim())
                                       .ToList();

        Console.Write("Сколько минут готовить? ");
        string timeText = Console.ReadLine() ?? "";
        if (timeText.Length == 0 || !timeText.All(char.IsDigit) || !int.TryParse(timeText, out int time))
        {
            Console.WriteLine("Время нужно написать цифрами");
            return;
        }

        Recipes.Add(new Recipe(name, ingredients, time));
        Console.WriteLine("Рецепт добавлен");
    }
}
