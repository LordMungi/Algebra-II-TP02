using System.Diagnostics;

namespace Algebra_II_TP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();

            int[] array = new int[10000];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rand.Next(0, 10000);
            }

            PrintArray("Desordenado:", array);
            Stopwatch time = Stopwatch.StartNew();
            Sorting.Insertion(array);
            time.Stop();
            PrintArray("Ordenado:", array);
            Console.WriteLine("Tiempo utilizado: " + time.Elapsed.Milliseconds + "ms");

        }

        private static void PrintArray(string label, int[] array)
        {
            Console.WriteLine(label);
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();
        }
    }
}
