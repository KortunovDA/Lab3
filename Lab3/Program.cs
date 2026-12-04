using System;
using System.IO;
using System.Text;

namespace Lab3;

internal class Program
{
    // Возвращает индекс найденного элемента или -1, если его нет.
    // Одно сравнение — один вызов CompareTo для пары ключей.
    static int BinarySearch(int[] a, int key, out int comparisons)
    {
        comparisons = 0;
        int left = 0, right = a.Length - 1;
        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            comparisons++;
            int cmp = a[mid].CompareTo(key);
            if (cmp == 0) return mid;
            if (cmp < 0) left = mid + 1;
            else right = mid - 1;
        }
        return -1;
    }

    // Чтение и проверка исходных данных; выполняются до поиска.
    static int[] ReadNumbers(string path)
    {
        string[] tokens = File.ReadAllText(path).Split(
            (char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        int[] a = new int[tokens.Length];
        for (int i = 0; i < a.Length; i++)
        {
            if (!int.TryParse(tokens[i], out a[i]))
                throw new FormatException($"Некорректное целое число: {tokens[i]}");
            if (i > 0 && a[i] < a[i - 1])
                throw new FormatException("Файл должен содержать числа по неубыванию.");
        }
        return a;
    }

    static int MaxComparisons(int n)
    {
        int c = 0;
        while (n > 0) { c++; n /= 2; }
        return c;
    }

    static void PrintResult(int[] a, int key)
    {
        int index = BinarySearch(a, key, out int c);
        string result = index < 0 ? "не найдено" : $"позиция {index + 1} (индекс {index})";
        Console.WriteLine($"N = {a.Length}; ключ = {key}; {result}");
        Console.WriteLine($"Сравнений: {c}; верхняя граница: {MaxComparisons(a.Length)}");
    }

    static void RunTests()
    {
        Console.WriteLine("Тестирование бинарного поиска в файлах:");
        foreach (int n in new[] { 10, 100, 1000 })
        {
            string name = $"input{n}.txt";
            int[] a = ReadNumbers(Path.Combine(AppContext.BaseDirectory, name));
            if (a.Length != n) throw new FormatException($"Неверный размер файла {name}");
            Console.WriteLine($"\n{name}: {n} элементов");
            PrintResult(a, a[0]);
            PrintResult(a, a[(n - 1) / 2]);
            PrintResult(a, a[n - 1]);
            // В контрольных файлах все числа четные, поэтому 1 отсутствует.
            PrintResult(a, 1);
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Алгоритмы и структуры данных. Задание 2, практическая часть, задание 1, вариант 17");
        Console.WriteLine("Выполнил: Кортунов Д.А., группа ИСз-256у");
        while (true)
        {
            Console.WriteLine("\n1 — поиск в файле; 2 — тесты (10, 100, 1000); 0 — выход");
            Console.Write("Выбор: ");
            string? choice = Console.ReadLine();
            if (choice == null || choice == "0") return;
            try
            {
                if (choice == "1")
                {
                    Console.Write("Путь к файлу (Enter — input.txt): ");
                    string? path = Console.ReadLine();
                    if (path == null) return;
                    path = path.Trim().Trim('"');
                    if (path.Length == 0) path = Path.Combine(AppContext.BaseDirectory, "input.txt");
                    int[] a = ReadNumbers(path);
                    Console.WriteLine($"Файл: {Path.GetFileName(path)}; элементов: {a.Length}");
                    if (a.Length <= 20) Console.WriteLine("Последовательность: " + string.Join(" ", a));
                    Console.Write("Введите искомое целое число: ");
                    string? keyText = Console.ReadLine();
                    if (keyText == null) return;
                    if (!int.TryParse(keyText, out int key))
                    { Console.WriteLine("Ошибка: требуется целое число."); continue; }
                    PrintResult(a, key);
                }
                else if (choice == "2") RunTests();
                else Console.WriteLine("Неизвестный пункт меню.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException or ArgumentException)
            { Console.WriteLine("Ошибка: " + ex.Message); }
        }
    }
}
