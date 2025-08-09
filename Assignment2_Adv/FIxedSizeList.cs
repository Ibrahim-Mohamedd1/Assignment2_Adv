using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2_Adv
{
    internal class FixedSizeList<T>
    {
        private T[] _items;
        private int _size;
        private int _count;

        public int Count => _count;
        public int Capacity => _size;

        public FixedSizeList(int size)
        {
            _size = size;
            _items = new T[size];
            _count = 0;
        }

        public void Add(T items)
        {
            if (_count == _size)
                throw new ArgumentException("The list is Full");
            
            _items[_count++] = items;
        }

        public T Get(int index)
        {
            if(index < 0 || index >= _items.Length)
                throw new ArgumentOutOfRangeException("index");
            return _items[index];
        }

        
    }
}
