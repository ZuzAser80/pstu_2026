using System.Collections;
using LabsUtil;
using Lab10;

namespace Lab11;

/// <summary>
/// Задание 11.1: необобщённая коллекция SortedList (System.Collections).
/// Ключ — имя организации, значение — объект иерархии Lab10.
/// </summary>
public class Task1
{
    private readonly SortedList _collection = new();

    public int Count => _collection.Count;

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== Задание 11.1: SortedList ===");
            Console.WriteLine($"Элементов в коллекции: {_collection.Count}");
            Console.WriteLine("1 - добавить случайный объект");
            Console.WriteLine("2 - добавить объект вручную");
            Console.WriteLine("3 - удалить объект по имени");
            Console.WriteLine("4 - запрос 1: количество элементов заданного типа");
            Console.WriteLine("5 - запрос 2: печать элементов заданного типа");
            Console.WriteLine("6 - запрос 3: найти элемент по имени");
            Console.WriteLine("7 - перебрать коллекцию через foreach");
            Console.WriteLine("8 - клонировать коллекцию");
            Console.WriteLine("9 - сортировка и поиск (SortedList уже отсортирован)");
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
                    FindByName(PstuUtil.TryReadT<string>("Имя для поиска: "));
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
        if (_collection.ContainsKey(item.Name))
        {
            Console.WriteLine("Элемент с таким именем уже есть в коллекции.");
            return;
        }

        _collection.Add(item.Name, item);
        Console.WriteLine("Элемент добавлен.");
        item.Show();
    }

    private void Remove(string name)
    {
        if (!_collection.ContainsKey(name))
        {
            Console.WriteLine("Элемент не найден.");
            return;
        }

        _collection.Remove(name);
        Console.WriteLine("Элемент удалён.");
    }

    /// <summary>Запрос 1: количество элементов заданного типа.</summary>
    private void CountByType()
    {
        string typeName = HierarchyHelper.TypeName(HierarchyHelper.ReadTypeIndex());
        int count = 0;
        foreach (DictionaryEntry entry in _collection)
        {
            if (entry.Value!.GetType().Name == typeName)
            {
                count++;
            }
        }

        Console.WriteLine($"Элементов типа {typeName}: {count}");
    }

    /// <summary>Запрос 2: печать элементов заданного типа.</summary>
    private void PrintByType()
    {
        string typeName = HierarchyHelper.TypeName(HierarchyHelper.ReadTypeIndex());
        int printed = 0;
        foreach (DictionaryEntry entry in _collection)
        {
            if (entry.Value!.GetType().Name == typeName)
            {
                ((Organisation)entry.Value).Show();
                printed++;
            }
        }

        Console.WriteLine($"Напечатано элементов типа {typeName}: {printed}");
    }

    /// <summary>Запрос 3: поиск элемента по ключу (имени).</summary>
    private void FindByName(string name)
    {
        if (!_collection.ContainsKey(name))
        {
            Console.WriteLine("Элемент не найден.");
            return;
        }

        Console.WriteLine("Элемент найден:");
        ((Organisation)_collection[name]!).Show();
    }

    /// <summary>Перебор элементов коллекции с помощью foreach.</summary>
    private void PrintAll()
    {
        if (_collection.Count == 0)
        {
            Console.WriteLine("Коллекция пуста.");
            return;
        }

        Console.WriteLine("Содержимое коллекции (foreach по DictionaryEntry):");
        foreach (DictionaryEntry entry in _collection)
        {
            Console.WriteLine($"Ключ: {entry.Key}");
            ((Organisation)entry.Value!).Show();
        }
    }

    /// <summary>Клонирование коллекции: SortedList реализует ICloneable.</summary>
    private void CloneDemo()
    {
        var clone = (SortedList)_collection.Clone();
        Console.WriteLine($"Оригинал: {_collection.Count} элементов, клон: {clone.Count} элементов.");
        Console.WriteLine("Клон — отдельная коллекция (список скопирован поверхностно: объекты общие).");
        foreach (DictionaryEntry entry in clone)
        {
            Console.WriteLine($"Ключ клона: {entry.Key}");
        }
    }

    /// <summary>
    /// SortedList хранит пары в порядке ключей, поэтому дополнительной сортировки не требуется.
    /// Поиск выполняется по ключу методом ContainsKey и через IndexOfKey.
    /// </summary>
    private void SortAndSearch()
    {
        if (_collection.Count == 0)
        {
            Console.WriteLine("Коллекция пуста.");
            return;
        }

        Console.WriteLine("Ключи в порядке сортировки (GetByIndex):");
        for (int i = 0; i < _collection.Count; i++)
        {
            Console.WriteLine($"  {i}: {_collection.GetByIndex(i)}");
        }

        string name = PstuUtil.TryReadT<string>("Имя для поиска: ");
        int index = _collection.IndexOfKey(name);
        Console.WriteLine(index >= 0
            ? $"Ключ '{name}' найден, индекс: {index}"
            : $"Ключ '{name}' не найден (IndexOfKey вернул {index})");
    }
}
