public class Program
{
    private static List<string> names = new List<string> { "Омлет", "Овощной салат", "Паста с сыром" };
    private static List<List<string>> ingredients = new List<List<string>>
    {
        new List<string> { "яйца", "молоко", "соль" },
        new List<string> { "помидоры", "огурцы", "масло" },
        new List<string> { "макароны", "сыр", "сливки" }
    };
    private static List<int> times = new List<int> { 10, 15, 20 };

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - показать все рецепты");
            Console.WriteLine("2 - найти рецепт по продукту");
            Console.WriteLine("3 - добавить рецепт");
            Console.WriteLine("0 - выход");

            Console.Write("Выбери пункт: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                ShowAll();
            }
            else if (choice == "2")
            {
                Search();
            }
            else if (choice == "3")
            {
                Add();
            }
            else if (choice == "0")
            {
                Console.WriteLine("Пока");
                break;
            }
            else
            {
                Console.WriteLine("Такого пункта нет");
            }
        }
    }

    private static void ShowAll()
    {
        if (names.Count == 0)
        {
            Console.WriteLine("Книга пустая");
            return;
        }

        for (int i = 0; i < names.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {names[i]} - {times[i]} мин");
        }
    }

    private static void Search()
    {
        Console.Write("Какой продукт ищем? ");
        string product = Console.ReadLine();
        if (product == null)
        {
            product = "";
        }
        product = product.ToLower();

        bool foundAny = false;
        for (int i = 0; i < names.Count; i++)
        {
            bool hasProduct = false;
            for (int j = 0; j < ingredients[i].Count; j++)
            {
                if (ingredients[i][j].ToLower().Contains(product))
                {
                    hasProduct = true;
                    break;
                }
            }

            if (hasProduct)
            {
                foundAny = true;
                Console.WriteLine(names[i]);
                Console.WriteLine("Продукты:");
                for (int j = 0; j < ingredients[i].Count; j++)
                {
                    Console.WriteLine("  " + ingredients[i][j]);
                }
            }
        }

        if (!foundAny)
        {
            Console.WriteLine("Ничего не нашлось");
        }
    }

    private static void Add()
    {
        Console.Write("Название блюда: ");
        string name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Название пустое, рецепт не сохранён");
            return;
        }

        Console.Write("Продукты через запятую: ");
        string text = Console.ReadLine();
        if (text == null)
        {
            text = "";
        }

        string[] parts = text.Split(',');
        List<string> ingList = new List<string>();
        for (int i = 0; i < parts.Length; i++)
        {
            ingList.Add(parts[i].Trim());
        }

        Console.Write("Сколько минут готовить? ");
        string timeText = Console.ReadLine();
        int time;
        if (!int.TryParse(timeText, out time) || time < 0)
        {
            Console.WriteLine("Время нужно написать цифрами");
            return;
        }

        names.Add(name);
        ingredients.Add(ingList);
        times.Add(time);
        Console.WriteLine("Рецепт добавлен");
    }
}
