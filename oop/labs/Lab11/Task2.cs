using LabsUtil;
using Lab10;

namespace Lab11;

/// <summary>
/// Задание 11.2: обобщённая коллекция List&lt;Organisation&gt;.
/// </summary>
public class Task2
{
    private readonly List<Organisation> _collection = [];

    public int Count => _collection.Count;

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== Задание 11.2: List<Organisation> ===");
            Console.WriteLine($"Элементов в коллекции: {_collection.Count}");
            Console.WriteLine("1 - добавить случайный объект");
            Console.WriteLine("2 - добавить объект вручную");
            Console.WriteLine("3 - удалить объект по имени");
            Console.WriteLine("4 - запрос 1: количество элементов заданного типа");
            Console.WriteLine("5 - запрос 2: печать элементов заданного типа");
            Console.WriteLine("6 - запрос 3: количество элементов с доходом не меньше заданного");
            Console.WriteLine("7 - перебрать коллекцию через foreach");
            Console.WriteLine("8 - клонировать коллекцию");
            Console.WriteLine("9 - сортировка и бинарный поиск");
            Console.WriteLine("0 - вернуться в главное меню");

            int choice = PstuUtil.TryReadT<int>("Выбор: ", 0, 9);
            switch (choice)
            {
                case 1:
                    Add(random: true);
                    break;
                case 2:
                    Add(random: false);
                    break;
                case 3:
                    Remove(PstuUtil.TryReadT<string>("Имя для удаления: "));
                    break;
                case 4:
                    CountByType();
                    break;
                case 5:
                    PrintByType();
                    break;
                case 6:
                    CountByMoney();
                    break;
                case 7:
                    PrintAll();
                    break;
                case 8:
                    CloneDemo();
                    break;
                case 9:
                    SortAndSearch();
                    break;
                case 0:
                    return;
            }
        }
    }

    private void Add(bool random)
    {
        Organisation item = HierarchyHelper.Create(HierarchyHelper.ReadTypeIndex(), random);
        if (_collection.Any(existing => existing.Name == item.Name))
        {
            Console.WriteLine("Элемент с таким именем уже есть в коллекции.");
            return;
        }

        _collection.Add(item);
        Console.WriteLine("Элемент добавлен.");
        item.Show();
    }

    private void Remove(string name)
    {
        int removed = _collection.RemoveAll(item => item.Name == name);
        Console.WriteLine(removed > 0 ? $"Удалено элементов: {removed}" : "Элемент не найден.");
    }

    /// <summary>Запрос 1: количество элементов заданного типа.</summary>
    private void CountByType()
    {
        string typeName = HierarchyHelper.TypeName(HierarchyHelper.ReadTypeIndex());
        int count = _collection.Count(item => item.GetType().Name == typeName);
        Console.WriteLine($"Элементов типа {typeName}: {count}");
    }

    /// <summary>Запрос 2: печать элементов заданного типа.</summary>
    private void PrintByType()
    {
        string typeName = HierarchyHelper.TypeName(HierarchyHelper.ReadTypeIndex());
        var items = _collection.Where(item => item.GetType().Name == typeName).ToList();
        foreach (Organisation item in items)
        {
            item.Show();
        }

        Console.WriteLine($"Напечатано элементов типа {typeName}: {items.Count}");
    }

    /// <summary>Запрос 3: количество элементов с доходом не меньше заданного.</summary>
    private void CountByMoney()
    {
        int threshold = PstuUtil.TryReadT<int>("Минимальный доход: ");
        int count = _collection.Count(item => item.AnnualMoneyEarned >= threshold);
        Console.WriteLine($"Элементов с доходом не меньше {threshold}: {count}");
    }

    /// <summary>Перебор элементов коллекции с помощью foreach.</summary>
    private void PrintAll()
    {
        if (_collection.Count == 0)
        {
            Console.WriteLine("Коллекция пуста.");
            return;
        }

        Console.WriteLine("Содержимое коллекции (foreach):");
        foreach (Organisation item in _collection)
        {
            item.Show();
        }
    }

    /// <summary>Клонирование коллекции: List&lt;T&gt; + глубокое клонирование элементов.</summary>
    private void CloneDemo()
    {
        var clone = _collection.Select(item => (Organisation)item.Clone()).ToList();
        Console.WriteLine($"Оригинал: {_collection.Count} элементов, клон: {clone.Count} элементов.");
        Console.WriteLine("Элементы клонированы через Clone(), то есть являются отдельными объектами.");
        foreach (Organisation item in clone)
        {
            Console.WriteLine(item.Name);
        }
    }

    /// <summary>Сортировка через IComparer и поиск заданного элемента бинарным поиском.</summary>
    private void SortAndSearch()
    {
        if (_collection.Count == 0)
        {
            Console.WriteLine("Коллекция пуста.");
            return;
        }

        _collection.Sort(new NameComparer());
        Console.WriteLine("Коллекция после сортировки по имени:");
        PrintAll();

        string name = PstuUtil.TryReadT<string>("Имя для поиска: ");
        var pattern = new Organisation("", name, 0);
        int index = _collection.BinarySearch(pattern, new NameComparer());
        Console.WriteLine(index >= 0
            ? $"Элемент '{name}' найден, индекс: {index}"
            : $"Элемент '{name}' не найден (BinarySearch вернул {index})");
    }
}
