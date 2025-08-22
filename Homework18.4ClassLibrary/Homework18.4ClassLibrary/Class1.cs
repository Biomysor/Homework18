using System.Collections;

namespace Homework18._4ClassLibrary
{
    public class MyList<T> : IEnumerable<T>
    {
        private T[] _items;
        private int _count;
        public MyList()
        {
            _items = new T[4];
            _count = 0;
        }

        public void Add(T item)
        {
            if (_count == _items.Length)
            {
                Resize();
            }
            _items[_count++] = item;
        }

        private void Resize()
        {
            int newSize = _items.Length * 2;
            T[] newArray = new T[newSize];
            Array.Copy(_items, newArray, _items.Length);
            _items = newArray;
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    return default;
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    return;
                _items[index] = value;
            }
        }

        public int Count => _count;
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++)
                yield return _items[i];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }


    }
    static class ExtentionClass
    {
        public static T[] GetArray<T>(this MyList<T> list)
        {
            T[] result = new T[list.Count];
            for (int i = 0; i < list.Count; i++)
            {
                result[i] = list[i];
            }
            return result;
        }
    }
}
