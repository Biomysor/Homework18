using System.Collections;

namespace Task1
{
    public class MyDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
    {
        private List<KeyValuePair<TKey, TValue>> items;
        private int _count;
        public MyDictionary()
        {
            items = new List<KeyValuePair<TKey, TValue>>();
            _count = 0;
        }
        public void Add(TKey key, TValue value)
        {
            foreach (var pair in items)
            {
                if (pair.Key.Equals(key))
                    throw new ArgumentException($"ключ {key} уже існує");
            }

            items.Add(new KeyValuePair<TKey, TValue>(key, value));
        }

        public TValue this[TKey key]
        {
            get
            {
                foreach (var pair in items)
                {
                    if (EqualityComparer<TKey>.Default.Equals(pair.Key, key))
                        return pair.Value;
                }
                throw new KeyNotFoundException($"Значення за ключем {key} не знайдено!");
            }
            set
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (EqualityComparer<TKey>.Default.Equals(items[i].Key, key))
                    {
                        items[i] = new KeyValuePair<TKey, TValue>(key, value);
                        return;
                    }
                }
                items.Add(new KeyValuePair<TKey, TValue>(key, value));
            }
        }

        public int Count => items.Count;
        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            return items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        public void MethodForTask2()
        {
            Console.WriteLine("Метод із зовнішнього складання!");
        }
    }

}
