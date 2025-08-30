using System;

public class Program
{
    public static SortedSet<int> RemoveDuplicatesAndSortList(List<int> list)
    {
        return new SortedSet<int>(list);
    }
    public static void Main()
    {
        List<int> list = new List<int> { 1, 1, 2, 1, 4, 5, 6, 4, 3, 2 };
        SortedSet<int> set = RemoveDuplicatesAndSortList(list);

        Console.WriteLine(string.Join(", ", set));

        Console.ReadKey();

    }
}