using System;
using System.Collections.Generic;
using System.Text;

namespace Student_Registry_Generic
{
    public class Registry<T>
    {
        private List<T> _items = new(); // what does it do? why new()?
        public void Add(T item)
        {
            _items.Add(item);
        }
        public void Remove(T item)
        {
            // Guard clause — fail fast before attempting removal
            if (!_items.Contains(item))
                throw new InvalidOperationException("Item not found");
            _items.Remove(item);
        }
        public T GetByIndex(int i)
        {
            if (i < 0 || i >= _items.Count)
                throw new ArgumentOutOfRangeException("Invalid index");
            return _items[i];
        }

        public List<T> GetAll()
        {
            return _items;   
        }

        public int Count()
        {
            return _items.Count;
        }

    }
}
