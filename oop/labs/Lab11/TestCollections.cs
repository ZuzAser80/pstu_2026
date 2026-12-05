using System.Diagnostics;
using Lab10;

namespace Lab11;

/// <summary>
/// Производный класс иерархии Lab10 для задания 11.3.
/// Базовый класс отношения — Organisation, производный — TestFactory (наследник Factory).
/// </summary>
public class TestFactory : Factory
{
    public TestFactory(string address, string name, int money, ProductTypeEnum productType,
        Worker[] workers, int engineers)
        : base(address, name, money, productType, workers, engineers)
    {
    }

    public TestFactory(TestFactory mold) : base(mold)
    {
    }

    /// <summary>
    /// Свойство производного класса, возвращающее ссылку на новый объект базового класса.
    /// TODO: перенести это свойство в производный класс проекта Lab10 (например, в Factory).
    /// </summary>
    public Organisation BaseOrganisation => new(Name, Address, AnnualMoneyEarned, Workers);

    public override string ToString() =>
        $"Factory: {Name}, {Address}, доход={AnnualMoneyEarned}, тип={ProductType}, инженеров={EngineerCount}";
}

/// <summary>
/// Задание 11.3: четыре коллекции с одинаковыми по содержимому элементами.
/// Коллекция_1 = Queue, Коллекция_2 = SortedDictionary (вариант 4).
/// </summary>
public class TestCollections
{
    public Queue<TestFactory> Collection1 { get; } = new();
    public Queue<string> Collection2 { get; } = new();
    public SortedDictionary<Organisation, TestFactory> Collection3 { get; } = new();
    public SortedDictionary<string, TestFactory> Collection4 { get; } = new();

    public int Count => Collection1.Count;

    public TestCollections(int count = 1000)
    {
        for (int i = 0; i < count; i++)
        {
            Add(CreateItem(i));
        }
    }

    private static TestFactory CreateItem(int index) => new(
        address: $"Address-{index:D4}",
        name: $"Factory-{index:D4}",
        money: 1000 + index,
        productType: (ProductTypeEnum)(index % 4 + 1),
        workers: [new Worker($"Worker-{index:D4}", index % 40, $"Workshop-{index % 5}", $"Profession-{index % 3}")],
        engineers: index % 20);

    public void Add(TestFactory item)
    {
        string stringKey = item.ToString();
        Organisation baseKey = item.BaseOrganisation;

        if (Collection3.ContainsKey(baseKey) || Collection4.ContainsKey(stringKey))
        {
            throw new ArgumentException("Элемент с таким ключом уже есть в коллекции.", nameof(item));
        }

        Collection1.Enqueue(item);
        Collection2.Enqueue(stringKey);
        Collection3.Add(baseKey, item);
        Collection4.Add(stringKey, item);
    }

    /// <summary>
    /// Удаление элемента по индексу из всех четырёх коллекций.
    /// Queue не поддерживает удаление из середины, поэтому очередь пересоздаётся.
    /// </summary>
    public void RemoveAt(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        TestFactory[] items = Collection1.ToArray();
        TestFactory target = items[index];

        Collection1.Clear();
        Collection2.Clear();
        for (int i = 0; i < items.Length; i++)
        {
            if (i == index)
            {
                continue;
            }

            Collection1.Enqueue(items[i]);
            Collection2.Enqueue(items[i].ToString());
        }

        Collection3.Remove(target.BaseOrganisation);
        Collection4.Remove(target.ToString());
    }

    public void RemoveByName(string name)
    {
        int index = Array.FindIndex(Collection1.ToArray(), item => item.Name == name);
        if (index < 0)
        {
            Console.WriteLine("Элемент не найден.");
            return;
        }

        RemoveAt(index);
    }

    public static void RunDemo()
    {
        var collections = new TestCollections(1000);
        Console.WriteLine($"Создано по {collections.Count} элементов в каждой из четырёх коллекций.");

        TestFactory extra = CreateItem(9999);
        collections.Add(extra);
        Console.WriteLine($"После Add: {collections.Count} элементов в каждой коллекции.");
        collections.RemoveByName(extra.Name);
        Console.WriteLine($"После RemoveByName: {collections.Count} элементов в каждой коллекции.");

        Measure(collections);
    }

    private static void Measure(TestCollections collections)
    {
        TestFactory[] items = collections.Collection1.ToArray();

        // Ищем копии содержимого, а не ссылки на элементы коллекции.
        (string Label, TestFactory Value)[] targets =
        [
            ("первый", new TestFactory(items[0])),
            ("центральный", new TestFactory(items[items.Length / 2])),
            ("последний", new TestFactory(items[^1])),
            ("отсутствующий", new TestFactory("Нет", "Absent", -1, ProductTypeEnum.NONE, [], 0))
        ];

        // Прогрев JIT: иначе первое измерение содержит шум компиляции методов.
        _ = MeasureOnce(collections, targets[0].Value);

        Console.WriteLine("\n=== Результаты поиска (время в тактах Stopwatch) ===");
        Console.WriteLine($"{"Элемент",-16} {"Contains<T>",-18} {"Contains<string>",-20} {"ContainsKey<TKey>",-21} {"ContainsKey<string>",-21} {"ContainsValue",-18}");

        foreach (var (label, target) in targets)
        {
            var (q1, q2, d1, d2, value) = MeasureOnce(collections, target);

            Console.WriteLine(
                $"{label,-16} " +
                $"{$"{q1.Ticks} / {(q1.Found ? "да" : "нет")}",-18} " +
                $"{$"{q2.Ticks} / {(q2.Found ? "да" : "нет")}",-20} " +
                $"{$"{d1.Ticks} / {(d1.Found ? "да" : "нет")}",-21} " +
                $"{$"{d2.Ticks} / {(d2.Found ? "да" : "нет")}",-21} " +
                $"{$"{value.Ticks} / {(value.Found ? "да" : "нет")}",-18}");
        }

        Console.WriteLine();
        Console.WriteLine("Анализ:");
        Console.WriteLine("- Queue<T>.Contains и Queue<string>.Contains просматривают элементы последовательно (O(n)):");
        Console.WriteLine("  первый элемент находится сразу, центральный — примерно после половины очереди, последний и отсутствующий — после полного обхода.");
        Console.WriteLine("- SortedDictionary.ContainsKey работает за O(log n): время почти не зависит от положения элемента.");
        Console.WriteLine("  Поиск по строковому ключу медленнее, чем по Organisation: сравнение строк дороже сравнения целого дохода в CompareTo.");
        Console.WriteLine("- SortedDictionary.ContainsValue просматривает значения линейно (O(n)) и сравнивает объекты по всем полям, поэтому заметно медленнее поиска по ключу.");
    }

    private static (
        (long Ticks, bool Found) ContainsTyped,
        (long Ticks, bool Found) ContainsString,
        (long Ticks, bool Found) KeyTyped,
        (long Ticks, bool Found) KeyString,
        (long Ticks, bool Found) Value)
        MeasureOnce(TestCollections collections, TestFactory target)
    {
        string stringKey = target.ToString();
        Organisation baseKey = target.BaseOrganisation;

        return (
            Time(() => collections.Collection1.Contains(target)),
            Time(() => collections.Collection2.Contains(stringKey)),
            Time(() => collections.Collection3.ContainsKey(baseKey)),
            Time(() => collections.Collection4.ContainsKey(stringKey)),
            Time(() => collections.Collection3.ContainsValue(target)));
    }

    private static (long Ticks, bool Found) Time(Func<bool> operation)
    {
        var stopwatch = Stopwatch.StartNew();
        bool found = operation();
        stopwatch.Stop();
        return (stopwatch.ElapsedTicks, found);
    }
}
