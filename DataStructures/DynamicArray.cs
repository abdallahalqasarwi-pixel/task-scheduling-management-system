namespace task_scheduling_management_system.DataStructures
{
    public class DynamicArray<T>
    {
        private T[] _items;
        private int _count;
        private const int InitialCapacity = 4;

        public int Count => _count;
        public int Capacity => _items.Length;

        public DynamicArray()
        {
            _items = new T[InitialCapacity];
            _count = 0;
        }

        public DynamicArray(int initialCapacity)
        {
            _items = new T[initialCapacity];
            _count = 0;
        }

        public void Add(T item)
        {
            if (_count >= _items.Length)
            {
                Resize(_items.Length * 2);
            }
            _items[_count] = item;
            _count++;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException("Index out of range");
            return _items[index];
        }

        public void Set(int index, T item)
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException("Index out of range");
            _items[index] = item;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _count)
                throw new IndexOutOfRangeException("Index out of range");

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }
            _count--;
        }

        public bool Contains(T item)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_items[i]!.Equals(item))
                    return true;
            }
            return false;
        }

        public void Clear()
        {
            _count = 0;
        }

        private void Resize(int newCapacity)
        {
            T[] newItems = new T[newCapacity];
            for (int i = 0; i < _count; i++)
            {
                newItems[i] = _items[i];
            }
            _items = newItems;
        }

        public T this[int index]
        {
            get => index >= 0 && index < _count ? _items[index] : default;
            set
            {
                if (index >= 0 && index < _count)
                    _items[index] = value!;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++)
            {
                yield return _items[i];
            }
        }
    }
}
