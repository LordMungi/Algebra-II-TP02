
using System.Diagnostics;
using System.Numerics;
using System.Runtime.ExceptionServices;

namespace Algebra_II_TP02
{
    public static class Sorting
    {
        #region General
        private static readonly Random rand = new Random();

        private static void Swap<T>(T[] array, int i, int j)
        {
            T temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
        private static T GetMax<T>(T[] array) where T : IComparable
        {
            T max = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (max.CompareTo(array[i]) < 0)
                    max = array[i];
            }
            return max;
        }
        private static bool IsSorted<T>(T[] array) where T : IComparable
        {
            int i = 0;
            while (i < array.Length - 1)
            {
                if (array[i].CompareTo(array[i + 1]) > 0)
                    return false;
                i++;
            }
            return true;
        }
        private static void Shuffle<T>(T[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Swap(array, i, rand.Next(0, array.Length));
            }
        }
        #endregion

        #region Bitonic
        /*
         * Divide el array en dos y ordena una mitad ascendentemente y la otra descendentemente. Luego, mezcla estas dos mitades, ordenándolas en el proceso. 
         * Esto se repite recursivamente.
         * 
         * Time: 
         *  Best    O(n log^2 n)
         *  Average O(n log^2 n)
         *  Worst   O(n log^2 n)
         *  
         * Memory:
         *  O(log n) debido al espacio en el stack por la recursividad
         *  
         * Notes:
         *  Funciona muy bien en hardware de procesamiento paralelo
         */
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
        /*
         * Busca el menor elemento en el array y lo va moviendo al inicio.
         * 
         * Time: 
         *  Best    O(n^2)
         *  Average O(n^2)
         *  Worst   O(n^2)
         *  
         * Memory:
         *  O(1)
         */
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
        /*
         * Itera hacia adelante, swappeando el numero más grande, y luego hacia atrás con el más chico hasta que esté ordenado
         * 
         * Time: 
         *  Best    O(n)
         *  Average O(n^2)
         *  Worst   O(n^2)
         *  
         * Memory:
         *  O(1)
         */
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

        #region Quick
        /*
         * Elige un elemento de pivote y compara el array en base a este, ubicando los elementos más pequeños al inicio de la secuencia
         * y finalmente agregando el pivote al final. Esto se repite recursivamente hasta que se ordene por completo.
         * 
         * Time: 
         *  Best    O(n log n)
         *  Average O(n log n)
         *  Worst   O(n^2)
         *  
         * Memory:
         *  Best    O(log n) por el espacio en el stack por la recursividad
         *  Worst   O(n) si las particiones están muy desbalanceadas
         *  
         * Notes:
         *  El peor caso en tiempo sucede si se elige como pivote el elemento más grande o más chico repetidamente.
         *  Suele pasar en arrays ya ordenados.
         */
        public static void Quick<T>(T[] array) where T : IComparable
        {
            QuickSort(array, 0, array.Length - 1);
        }
        private static void QuickSort<T>(T[] array, int start, int end) where T : IComparable
        {
            if (start < end)
            {
                int partition = QuickPartition(array, start, end);
                QuickSort(array, start, partition - 1);
                QuickSort(array, partition + 1, end);
            }
        }
        private static int QuickPartition<T>(T[] array, int start, int end) where T : IComparable
        {
            int medianIndex = QuickFindPivot(array, start, end);
            Swap(array, medianIndex, end);

            int pivot = end;
            int i = start - 1;

            for (int j = start; j < end; j++)
            {
                if (array[j].CompareTo(array[pivot]) < 0)
                {
                    i++;
                    Swap(array, i, j);
                }
            }
            Swap(array, i + 1, end);
            return i + 1;
        }
        private static int QuickFindPivot<T>(T[] array, int start, int end) where T : IComparable
        {
            int mid = start + (end - start / 2);

            if (array[mid].CompareTo(array[start]) < 0)
                Swap(array, start, mid);

            if (array[end].CompareTo(array[start]) < 0)
                Swap(array, start, end);

            if (array[end].CompareTo(array[mid]) < 0)
                Swap(array, mid, end);

            return mid;
        }
        #endregion

        #region Radix LSD
        /*
         * Compara los elementos en base a los dígitos, en vez de al elemento entero en sí. 
         * 
         * Time: 
         *  Best    O(d * (n + b)), siendo d el numero de digitos, n el numero de elementos, y b la base del sistema de numeros (por lo general, 10)
         *  Average O(d * (n + b))
         *  Worst   O(d * (n + b))
         *  
         * Memory:
         *  O(n + b)
         */
        public static void RadixLSD(int[] array)
        {
            int max = GetMax(array);

            for (int exponent = 1; max / exponent > 0; exponent *= 10)
            {
                RadixLSDCount(array, exponent);
            }
        }
        private static void RadixLSDCount(int[] array, int exponent)
        {
            int[] output = new int[array.Length];
            int[] count = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

            // Cuenta cuántos elementos hay que contengan ese dígito
            for (int i = 0; i < array.Length; i++)
                count[array[i] / exponent % 10]++;

            // Suma la cantidad de elementos de cada dígito anterior para obtener la posición en el array de output del último elemento con ese dígito
            for (int i = 1; i < 10; i++)
                count[i] += count[i - 1];

            for (int i = array.Length - 1; i >= 0; i--)
            {
                // Se copia el valor de array[i] en output en la posición determinada por Count en base al dígito que tiene array[i]
                output[count[array[i] / exponent % 10] - 1] = array[i];
                count[array[i] / exponent % 10]--;
            }

            for (int i = 0; i < array.Length; i++)
                array[i] = output[i];
        }
        #endregion

        #region Shell
        /*
         * Compara elementos con un espacio entre medio, que se va reduciendo entre pasadas
         * 
         * Time: 
         *  Best    O(n log n) cuando está casi ordenado
         *  Average O(n^1.25)-O(n^1.5)
         *  Worst   O(n^2) con espacios simples como n/2, n/4, 1
         *  
         * Memory:
         *  O(1)
         */
        public static void Shell<T>(T[] array) where T : IComparable
        {
            int length = array.Length;
            for (int gap = length / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < length; i++)
                {
                    T aux = array[i];
                    int j = i;

                    // Mueve para adelante los elementos que sean menores a aux
                    while (j >= gap && array[j - gap].CompareTo(aux) > 0)
                    {
                        array[j] = array[j - gap];
                        j -= gap;
                    }
                    array[j] = aux;
                }
            }
        }
        #endregion

        #region Bogo
        /*
         * Reorganiza el array aleatoriamente y comprueba si está ordenado
         * 
         * Time: 
         *  Best    O(n) cuando está ya ordenado
         *  Average O(n*n!)
         *  Worst   O(?) no tiene límite 
         *  
         * Memory:
         *  O(1)
         */
        public static void Bogo<T>(T[] array) where T : IComparable
        {
            while (!IsSorted(array))
                Shuffle(array);
        }
        #endregion

        #region Radix MSD
        /*
         * Compara los elementos en base a los dígitos, en vez de al elemento entero en sí. Funciona como el LSD, pero empieza por los dígitos más grandes
         * 
         * Time: 
         *  Best    O(n) 
         *  Average O(d * (n + b))
         *  Worst   O(d * (n + b))
         *  
         * Memory:
         *  O(n + db)
         */
        public static void RadixMSD(int[] array)
        {
            int max = GetMax(array);
            int exponent = 1;

            while (max / exponent >= 10)
                exponent *= 10;

            RadixMSDCount(array, 0, array.Length, exponent);
        }
        private static void RadixMSDCount(int[] array, int start, int end, int exponent)
        {
            if (end - start <= 1 || exponent <= 0)
                return;

            int[] count = new int[10];
            int[] output = new int[end - start + 1];

            for (int i = start; i < end; i++)
                count[array[i] / exponent % 10]++;

            for (int i = 1; i < 10; i++)
                count[i] += count[i - 1];

            for (int i = end - 1; i >= start; i--)
            {
                output[count[array[i] / exponent % 10] - 1] = array[i];
                count[array[i] / exponent % 10]--;
            }

            for (int i = start; i < end; i++)
                array[i] = output[i - start];

            for (int i = 0; i < 10; i++)
                RadixMSDCount(array, start + count[i], i < 9 ? start + count[i + 1] : end, exponent / 10);
        }
        #endregion

        #region Intro
        /*
         * Es un método híbrido que combina Insertion, Heap, y Quick Sort para definir el método más eficiente dependiendo de las condiciones,
         * empieza usando Quick Sort hasta alcanzar un límite de profundidad, donde cambia a Heap Sort para evitar el peor caso del primero.
         * Cuando una partición llega a 16 elementos o menos, cambia a Insertion, que es más eficiente en arreglos chicos.
         * 
         * Time: 
         *  Best    O(n log n) 
         *  Average O(n log n)
         *  Worst   O(n log n) al evitar el peor caso del quicksort (O(n^2))
         *  
         * Memory:
         *  O(log n)
         */
        public static void Intro<T>(T[] array) where T : IComparable
        {
            IntroSort(array, 0, array.Length, 2 * (int)Math.Floor(Math.Log2(array.Length)));
        }
        private static void IntroSort<T>(T[] array, int start, int end, int depthLimit) where T : IComparable
        {
            if (end - start <= 16)
            {
                Insertion(array, start, end);
                return;
            }

            if (depthLimit == 0)
            {
                Heap(array, start, end);
                return;
            }

            int partition = QuickPartition(array, start, end - 1);
            IntroSort(array, start, partition, depthLimit - 1);
            IntroSort(array, start, partition + 1, depthLimit - 1);
        }
        #endregion

        #region Heap
        /*
         * Crea un árbol binario y va comparando los nodos con sus hijos, llevando los valores máximos a la raíz del nodo, luego
         * swappea esta raiz con el último espacio del array y vuelve a hacer lo mismo con los nodos que quedaron, ignorando este último.
         * 
         * Time: 
         *  Best    O(n log n) 
         *  Average O(n log n)
         *  Worst   O(n log n)
         *  
         * Memory:
         *  O(log n) por las llamadas recursivas
         */
        public static void Heap<T>(T[] array) where T : IComparable
        {
            Heap(array, 0, array.Length);
        }
        private static void Heap<T>(T[] array, int start, int end) where T : IComparable
        {
            if (end > array.Length)
                throw new ArgumentOutOfRangeException();

            int length = end - start;

            for (int i = length / 2 - 1; i >= 0; i--)
                HeapHeapify(array, length, i, start);

            for (int i = length - 1; i > 0; i--)
            {
                Swap(array, start, start + i);
                HeapHeapify(array, i, 0, start);
            }
        }
        private static void HeapHeapify<T>(T[] array, int length, int root, int offset) where T : IComparable
        {
            int largest = root;
            int left = 2 * root + 1;
            int right = 2 * root + 2;

            // Compara el nodo raíz con sus dos hijos y define cuál es el largest
            if (left < length && array[left + offset].CompareTo(array[largest + offset]) > 0)
                largest = left;
            if (right < length && array[right + offset].CompareTo(array[largest + offset]) > 0)
                largest = right;

            if (largest != root)
            {
                // Si el largest no es el root, swappea y recursa sobre la rama
                Swap(array, root + offset, largest + offset);
                HeapHeapify(array, length, largest, offset);
            }
        }
        #endregion

        #region Insertion
        /*
         * Compara los valores uno por uno, empezando por el índice 1 y comparando hacia atrás, y desplazando los valores si son mayores.
         * 
         * Time: 
         *  Best    O(n) si la lista ya está ordenada 
         *  Average O(n^2)
         *  Worst   O(n^2)
         *  
         * Memory:
         *  O(1)
         */
        public static void Insertion<T>(T[] array) where T : IComparable
        {
            Insertion(array, 0, array.Length);
        }
        private static void Insertion<T>(T[] array, int start, int end) where T : IComparable
        {
            if (end > array.Length)
                throw new ArgumentOutOfRangeException();

            for (int i = start + 1; i < end; i++)
            {
                T key = array[i];
                int j = i - 1;

                while (j >= start && array[j].CompareTo(key) > 0)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = key;
            }
        }
        #endregion

        #region Adaptive Merge
        /*
         * Variante del Merge Sort que detecta secuencias ya ordenadas y las fusiona de a pares usando el mismo algoritmo de Merge, hasta encontrar una única 
         * secuencia ordenada.
         * 
         * Time: 
         *  Best    O(n) si ya está ordenado
         *  Average O(n log n)
         *  Worst   O(n log n)
         *  
         * Memory:
         *  O(n) por los arrays auxiliares
         */
        public static void AdaptiveMerge<T>(T[] array) where T : IComparable
        {
            bool merged;

            do
            {
                merged = false;
                int start = 0;

                while (start < array.Length)
                {
                    // Busca la primera secuencia ordenada comparando hasta encontrar uno menor
                    int mid = start + 1;
                    while (mid < array.Length && array[mid - 1].CompareTo(array[mid]) <= 0)
                        mid++;

                    // Si esa secuencia llega hasta el final, está ordenada por completo y ya puede salir
                    if (mid == array.Length)
                        break;

                    // Busca la segunda secuencia
                    int end = mid + 1;
                    while (end < array.Length && array[end - 1].CompareTo(array[end]) <= 0)
                        end++;

                    MergeMerge(array, start, mid, end);
                    merged = true;
                    
                    // Define el inicio del siguiente par de secuencias como el final de esta
                    start = end;
                }
            } while (merged);
        }
        #endregion

        #region Merge
        /*
         * Divide el array en 2 recursivamente hasta tener divisiones de largo 1, y las vuelve a mezclar, ordenándolas en el proceso.
         * 
         * Time: 
         *  Best    O(n log n) 
         *  Average O(n log n)
         *  Worst   O(n log n)
         *  
         * Memory:
         *  O(n) por los arrays auxiliares
         */
        public static void Merge<T>(T[] array) where T : IComparable
        {
            MergeSort(array, 0, array.Length);
        }
        private static void MergeSort<T>(T[] array, int start, int end) where T : IComparable
        {
            if (end - start > 1)
            {
                int mid = start + (end - start) / 2;

                MergeSort(array, start, mid);
                MergeSort(array, mid, end);

                MergeMerge(array, start, mid, end);
            }
        }
        private static void MergeMerge<T>(T[] array, int start, int mid, int end) where T : IComparable
        {
            int halfL = mid - start;
            int halfR = end - mid;

            T[] left = new T[halfL];
            T[] right = new T[halfR];

            for (int i = 0; i < halfL; i++)
                left[i] = array[start + i];
            for (int i = 0; i < halfR; i++)
                right[i] = array[mid + i];

            int indexL = 0;
            int indexR = 0;
            int index = start;

            // Va lenando el array de output mezclando los valores de los arrays izquierdo y derecho en base al orden deseado
            while (indexL < halfL && indexR < halfR)
            {
                if (left[indexL].CompareTo(right[indexR]) <= 0)
                {
                    array[index] = left[indexL];
                    indexL++;
                }
                else
                {
                    array[index] = right[indexR];
                    indexR++;
                }
                index++;
            }

            // Agrega los elementos que sobraron al completarse uno de los arrays divididos
            while (indexL < halfL)
            {
                array[index] = left[indexL];
                indexL++;
                index++;
            }

            while (indexR < halfR)
            {
                array[index] = right[indexR];
                indexR++;
                index++;
            }
        }
        #endregion

        #region Bubble
        /*
         * Hace varias pasadas comparando los valores y swappeandolos si son menores al siguiente, ordenando en cada pasada los últimos valores.
         * 
         * Time: 
         *  Best    O(n) 
         *  Average O(n^2)
         *  Worst   O(n^2)
         *  
         * Memory:
         *  O(1)
         */
        public static void Bubble<T>(T[] array) where T : IComparable
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                bool swapped = false;
                for (int j = 1; j < array.Length - i; j++)
                {
                    if (array[j - 1].CompareTo(array[j]) > 0)
                    {
                        Swap(array, j - 1, j);
                        swapped = true;
                    }
                }
                if (!swapped)
                    break;
            }
        }
        #endregion

        #region Gnome
        /*
         * Compara dos valores: si están ordenados, avanza al siguiente, si no, los swappea y vuelve uno hacia atrás
         * 
         * Time: 
         *  Best    O(n) 
         *  Average O(n^2)
         *  Worst   O(n^2)
         *  
         * Memory:
         *  O(1)
         */
        public static void Gnome<T>(T[] array) where T : IComparable
        {
            int i = 0;
            while (i < array.Length)
            {
                if (i == 0)
                    i++;
                if (array[i].CompareTo(array[i - 1]) >= 0)
                    i++;
                else
                {
                    Swap(array, i, i - 1);
                    i--;
                }
            }
        }
        #endregion
    }
}
