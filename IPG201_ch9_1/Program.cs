using System;
using System.Linq;

namespace IPG201_ch9_1
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int[] values = { 2, 9, 5, 8, 3, 7, 1, 4, 8, 5 };
            Console.Write("Original array:");
            foreach (var element in values)
            {
                Console.Write(" {0}", element);
            }

            var filtered =
                from mxm in values
                where mxm > 4
                select mxm;

            Console.Write("\nArray values greater than 4:");

            foreach (var element in filtered)
            {
                Console.Write(" {0}", element);
            }

            var sorted =
                from dd in values
                orderby dd
                select dd;

            Console.Write("\nOriginal array, sorted:");
            foreach (var element in sorted)
            {
                Console.Write(" {0}", element);
            }

                var sortFilteredResults =
                from test in filtered
                orderby test descending
                select test;

            Console.Write("\nValues greater than 4, descending order (separately):");
            foreach (var element in sortFilteredResults)
            {
                Console.Write(" {0}", element);
            }

            var sortAndFilter =
                from ipg in values
                where ipg > 4
                orderby ipg descending
                select ipg;

            Console.Write("\nValues greater than 4, descending order (one query):");
            foreach (var element in sortAndFilter)
            {
                Console.Write(" {0}", element);
            }
            Console.WriteLine();
        }
    }
}
