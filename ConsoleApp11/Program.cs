using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Random random = new Random();
        double[] array = new double[10];
        int[] indices = new int[10];

        // Заполняем массив случайными числами от -10 до 10
        for (int i = 0; i < 10; i++)
        {
            array[i] = random.NextDouble() * 20 - 10; // [-10, 10)
            indices[i] = i;
        }

        Console.WriteLine("Исходный массив:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"{array[i]:F2} ");
        }

        // Сортируем индексы по значениям массива
        Array.Sort(indices, (a, b) => array[a].CompareTo(array[b]));

        Console.WriteLine("\nИндексы в порядке возрастания значений:");
        foreach (int index in indices)
        {
            Console.Write(index + " ");
        }

        Console.WriteLine("\nЗначения в отсортированном порядке:");
        foreach (int index in indices)
        {
            Console.Write($"{array[index]:F2} ");
        }
    }
}