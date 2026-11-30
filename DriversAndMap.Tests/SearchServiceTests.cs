using DriverAndMap.Services;
using DriversAndMap.Models;
using DriversAndMap.Services;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DriversAndMap.Tests
{
    [TestFixture]
    public class SearchServiceTests
    {
        private static readonly IDriverSearchService[] Services =
        {
            new LinearSearchService(),
            new SortedListSearchService(),
            new HeapSearchService()
        };

        private static List<Driver> MakeDrivers()
        {
            return new List<Driver>
            {
                new Driver(1, 0, 0),
                new Driver(2, 1, 0),
                new Driver(3, 0, 1),
                new Driver(4, 5, 5),
                new Driver(5, 3, 3),
                new Driver(6, 10, 10),
                new Driver(7, 2, 2),
            };
        }

        [TestCaseSource(nameof(Services))] 
        public void FindNearest_ReturnsFiveClosest(IDriverSearchService service)
        {
            var order = new Order(0, 0);
            var result = service.FindNearest(order, MakeDrivers());

            Assert.That(result.Count, Is.EqualTo(5));
            Assert.That(result[0].Id, Is.EqualTo(1));
        }

        [TestCaseSource(nameof(Services))]
        public void FindNearest_EmptyList(IDriverSearchService service)
        {
            var result = service.FindNearest(new Order(0, 0), new List<Driver>());
            Assert.That(result, Is.Empty);
        }

        [TestCaseSource(nameof(Services))]
        public void FindNearest_SortedByDistance(IDriverSearchService service)
        {
            var order = new Order(0, 0);
            var result = service.FindNearest(order, MakeDrivers());

            var dists = result.Select(d =>
            {
                long dx = d.X - order.X;
                long dy = d.Y - order.Y;
                return dx * dx + dy * dy;
            }).ToList();

            for (int i = 1; i < dists.Count; i++)
            {
                Assert.That(dists[i], Is.GreaterThanOrEqualTo(dists[i - 1]));
            }
        }
    }
}
