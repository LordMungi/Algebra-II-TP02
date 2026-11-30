namespace Algebra_II_TP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 9, 2, 3, 4, 1, 4, 5, 10 };

            PrintArray("Desordenado:", array);
            Sorting.AdaptiveMerge(array);
            PrintArray("Ordenado:", array);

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
