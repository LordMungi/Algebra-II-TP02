
using System.Diagnostics;
using System.Runtime.ExceptionServices;

namespace Algebra_II_TP02
{
    public static class Sorting
    {
        #region General
        private static void Swap<T>(T[] array, int i, int j)
        {
            T temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
        #endregion

        #region Bitonic
        // O(n log^2 n)
        public static void Bitonic<T>(T[] array) where T : IComparable
        {
            if ((array.Length & (array.Length - 1)) != 0)
                throw new ArgumentException("Invalid array: Length must be a power of 2.");

            BitonicSort(array, 0, array.Length, true);
        }
        private static void BitonicSort<T>(T[] array, int first, int count, bool ascending) where T : IComparable
        {
            if (count <= 1)                                        
                return;

            int c = count / 2;
            // Divide el array en dos, uno lo ordena ascendente y el otro descendente
            BitonicSort(array, first, c, true);
            BitonicSort(array, first + c, c, false);
            // Los mergea, creando uno solo ascendente
            BitonicMerge(array, first, count, ascending);
        }

        private static void BitonicMerge<T>(T[] array, int first, int count, bool ascending) where T : IComparable
        {
            if (count <= 1)
                return;

            int c = count / 2;
            // Itera desde el primer elemento hasta la mitad
            for (int i = first; i < first + c; i++)
            {
                // Compara con los elementos de la segunda mitad
                int comp = array[i].CompareTo(array[i + c]);
                if ((ascending && comp > 0) || (!ascending && comp < 0))
                    Swap(array, i, i + c);
            }

            // Repite el proceso en las mitades
            BitonicMerge(array, first, c, ascending);
            BitonicMerge(array, first + c, c, ascending);
        }
        #endregion

        #region Selection
        // O n^2
        public static void Selection<T>(T[] array) where T : IComparable
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[j].CompareTo(array[minIndex]) < 0)
                        minIndex = j;
                }

                if (minIndex != i)
                    Swap(array, i, minIndex);
            }
        }
        #endregion

        #region Cocktail
        public static void Cocktail<T>(T[] array) where T : IComparable
        {
            bool swapped;
            int start = 0;
            int end = array.Length;

            do
            {
                swapped = false;

                for (int i = start; i < end - 1; i++)
                {
                    if (array[i].CompareTo(array[i + 1]) > 0)
                    {
                        swapped = true;
                        Swap(array, i, i + 1);
                    }
                }
                end--;

                if (!swapped)
                    break;

                for (int i = end - 1; i >= start; i--)
                {
                    if (array[i].CompareTo(array[i + 1]) > 0)
                    {
                        swapped = true;
                        Swap(array, i, i + 1);
                    }
                }
                start++;

            } while (swapped == true);
        }
        #endregion
    }
}
