using DriversAndMap.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriversAndMap.Services
{
     public interface IDriverSearchService
     {
         string Name { get; }
         List<Driver> FindNearest(Order order, List<Driver> drivers, int count = 5);
     }
}
