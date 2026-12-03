using System;

namespace Lab2_Variant1
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Введите количество элементов массива: ");
            int n = int.Parse(Console.ReadLine());

            int[] array = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Элемент [{i}]: ");
                array[i] = int.Parse(Console.ReadLine());
            }

            ArrMax(array, out int maxValue, out int maxIndex);

            Console.WriteLine();
            Console.WriteLine($"Максимальный элемент: {maxValue}");
            Console.WriteLine($"Его индекс: {maxIndex}");

            Console.ReadKey();
        }

        static void ArrMax(int[] array, out int maxValue, out int maxIndex)
        {
            if (array == null || array.Length == 0)
                throw new ArgumentException("Массив не должен быть пустым.");

            maxValue = array[0];
            maxIndex = 0;

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > maxValue)
                {
                    maxValue = array[i];
                    maxIndex = i;
                }
            }
        }
    }
}