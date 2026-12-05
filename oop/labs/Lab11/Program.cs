using LabsUtil;

namespace Lab11;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== Лабораторная работа №11 (вариант 4) ===");
            Console.WriteLine("1 - задание 11.1: SortedList (System.Collections)");
            Console.WriteLine("2 - задание 11.2: List<T> (System.Collections.Generic)");
            Console.WriteLine("3 - задание 11.3: Queue<T> и SortedDictionary<K,T> (замеры)");
            Console.WriteLine("0 - выход");

            int choice = PstuUtil.TryReadT<int>("Выбор: ", 0, 3);
            switch (choice)
            {
                case 1:
                    new Task1().Run();
                    break;
                case 2:
                    new Task2().Run();
                    break;
                case 3:
                    TestCollections.RunDemo();
                    break;
                case 0:
                    return;
            }
        }
    }
}
