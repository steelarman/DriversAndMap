using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DriversAndMap.Models;

namespace DriversAndMap.Services
{
     public class LinearSearchService : IDriverSearchService
     {
          public string Name { get { return "LinearSearchService"; } }

          public List<Driver> FindNearest(Order order, List<Driver> drivers, int count = 5)
           {
            return drivers
            .OrderBy(d => DistanceSquared(d, order))
            .Take(count)
            .ToList();
          }

          private static long DistanceSquared(Driver d, Order o)
          {
               long dx = d.X - o.X;
               long dy = d.Y - o.Y;
               return dx * dx + dy * dy;
          }
     }
}
