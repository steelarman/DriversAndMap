using DriversAndMap.Models;
using DriversAndMap.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverAndMap.Services
{
    public class SortedListSearchService : IDriverSearchService
    {
        public string Name { get { return "SortedListSearchService"; } }

        public List<Driver> FindNearest(Order order, List<Driver> drivers, int count = 5)
        {
            var best = new List<KeyValuePair<long, Driver>>(count + 1);

            foreach (var d in drivers)
            {
                long dist = DistanceSquared(d, order);

                if (best.Count == count && dist >= best[best.Count - 1].Key)
                    continue;

                int idx = best.FindIndex(p => p.Key > dist);
                if (idx < 0) idx = best.Count;

                best.Insert(idx, new KeyValuePair<long, Driver>(dist, d));

                if (best.Count > count)
                    best.RemoveAt(best.Count - 1);
            }

            return best.Select(p => p.Value).ToList();
        }

        private static long DistanceSquared(Driver d, Order o)
        {
            long dx = d.X - o.X;
            long dy = d.Y - o.Y;
            return dx * dx + dy * dy;
        }
    }
}
