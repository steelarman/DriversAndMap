using DriversAndMap.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriversAndMap.Services
{
    public class HeapSearchService : IDriverSearchService
    {
        public string Name { get { return "HeapSearchService"; } }

        public List<Driver> FindNearest(Order order, List<Driver> drivers, int count = 5)
        {
            var heap = new MaxHeap(count);

            foreach (var d in drivers)
            {
                long dist = DistanceSquared(d, order);
                heap.Enqueue(dist, d);
            }

            var result = new List<Driver>();
            while (heap.Count > 0)
            {
                result.Add(heap.Dequeue());
            }

            result.Reverse();
            return result;
        }

        private static long DistanceSquared(Driver d, Order o)
        {
            long dx = d.X - o.X;
            long dy = d.Y - o.Y;
            return dx * dx + dy * dy;
        }
    }

    internal class MaxHeap
    {
        private readonly List<KeyValuePair<long, Driver>> _items = new List<KeyValuePair<long, Driver>>();
        private readonly int _maxCount;

        public MaxHeap(int maxCount)
        {
            _maxCount = maxCount;
        }

        public int Count { get { return _items.Count; } }

        public void Enqueue(long priority, Driver value)
        {
            _items.Add(new KeyValuePair<long, Driver>(priority, value));
            BubbleUp(_items.Count - 1);

            if (_items.Count > _maxCount)
            {
                Dequeue();
            }
        }

        public Driver Dequeue()
        {
            var root = _items[0];
            _items[0] = _items[_items.Count - 1];
            _items.RemoveAt(_items.Count - 1);
            BubbleDown(0);
            return root.Value;
        }

        private void BubbleUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;
                if (_items[index].Key <= _items[parentIndex].Key) break;

                var temp = _items[index];
                _items[index] = _items[parentIndex];
                _items[parentIndex] = temp;
                index = parentIndex;
            }
        }

        private void BubbleDown(int index)
        {
            int lastIndex = _items.Count - 1;
            while (true)
            {
                int leftChild = 2 * index + 1;
                int rightChild = 2 * index + 2;
                int largest = index;

                if (leftChild <= lastIndex && _items[leftChild].Key > _items[largest].Key)
                    largest = leftChild;

                if (rightChild <= lastIndex && _items[rightChild].Key > _items[largest].Key)
                    largest = rightChild;

                if (largest == index) break;

                var temp = _items[index];
                _items[index] = _items[largest];
                _items[largest] = temp;
                index = largest;
            }
        }
    }
}
