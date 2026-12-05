using LabsUtil;
using Lab10;

namespace Lab11;

/// <summary>
/// Создание объектов иерархии Lab10 для демонстрационных программ заданий 11.1 и 11.2.
/// </summary>
internal static class HierarchyHelper
{
    private static readonly string[] TypeNames =
    [
        "Dock",
        "Factory",
        "InsuranceCompany",
        "Library"
    ];

    internal static int ReadTypeIndex()
    {
        Console.WriteLine("Доступные типы объектов:");
        for (int i = 0; i < TypeNames.Length; i++)
        {
            Console.WriteLine($"  {i + 1} - {TypeNames[i]}");
        }

        return PstuUtil.TryReadT<int>("Выберите тип: ", 1, TypeNames.Length) - 1;
    }

    internal static string TypeName(int index) => TypeNames[index];

    internal static Organisation Create(int typeIndex, bool random)
    {
        Organisation item = typeIndex switch
        {
            0 => new Dock(),
            1 => new Factory(),
            2 => new InsuranceCompany(),
            3 => new Library(),
            _ => throw new ArgumentOutOfRangeException(nameof(typeIndex))
        };

        if (random)
        {
            item.RandomInit();
        }
        else
        {
            item.Init();
        }

        return item;
    }
}
