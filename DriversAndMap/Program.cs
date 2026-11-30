using DriverAndMap.Services;
using DriversAndMap.Models;
using DriversAndMap.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverAndMap
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("DriverAndMap\n");

            var rnd = new Random(42);
            var drivers = new List<Driver>();
            for (int i = 0; i < 1000; i++)
            {
                drivers.Add(new Driver(i, rnd.Next(1000), rnd.Next(1000)));
            }

            var order = new Order(500, 500);
            Console.WriteLine("Drivers: " + drivers.Count + ", order: " + order + "\n");

            var services = new IDriverSearchService[]
            {
                new LinearSearchService(),
                new SortedListSearchService(),
                new HeapSearchService()
            };

            // Бенчмарк
            foreach (var svc in services)
            {
                var sw = Stopwatch.StartNew();
                var nearest = svc.FindNearest(order, drivers);
                sw.Stop();

                Console.WriteLine("[" + svc.Name + "]  elapsed: " + sw.Elapsed.TotalMilliseconds.ToString("F3") + " ms");
                foreach (var d in nearest)
                    Console.WriteLine("   " + d);
                Console.WriteLine();
            }

            Console.WriteLine("Нажмите любую клавишу чтобы выйти");
            Console.ReadKey();
        }
    }
}
