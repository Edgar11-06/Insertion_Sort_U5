using System;
using Insertion_Sort_U5;

namespace Insertion_Sort_U5
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] datos = { 9, 5, 1, 4, 3 };

            Order.insertionSort(datos);

            Console.WriteLine("Arreglo ordenado (Inserción):");
            foreach (int n in datos)
                Console.Write(n + " ");
        }
    }
}
