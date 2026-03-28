using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace task21
{
    public class MyHashMap<K, V> : IEnumerable<KeyValuePair<K, V>>
    {
        private class Entry
        {
            public K Key { get; set; }
            public V Value { get; set; }
            public Entry Next { get; set; }

            public Entry(K key, V value)
            {
                Key = key;
                Value = value;
                Next = null;
            }
        }

        private Entry[] table;
        private int size;
        private float loadFactor;
        private static readonly int DEFAULT_CAPACITY = 16;
        private static readonly float DEFAULT_LOAD_FACTOR = 0.75f;

        public MyHashMap() : this(DEFAULT_CAPACITY, DEFAULT_LOAD_FACTOR) { }
        public MyHashMap(int initialCapacity) : this(initialCapacity, DEFAULT_LOAD_FACTOR) { }

        public MyHashMap(int initialCapacity, float loadFactor)
        {
            if (initialCapacity <= 0)
                throw new ArgumentException("Начальная ёмкость должна быть положительной");
            if (loadFactor <= 0 || float.IsNaN(loadFactor))
                throw new ArgumentException("Коэффициент загрузки должен быть положительным");

            table = new Entry[initialCapacity];
            this.loadFactor = loadFactor;
            size = 0;
        }

        private int GetIndex(object key)
        {
            if (key == null)
                return 0;
            int hash = key.GetHashCode();
            return Math.Abs(hash) % table.Length;
        }

        public void Clear()
        {
            table = new Entry[table.Length];
            size = 0;
        }

        public bool ContainsKey(object key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            int index = GetIndex(key);
            Entry current = table[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                    return true;
                current = current.Next;
            }
            return false;
        }

        public bool ContainsValue(object value)
        {
            foreach (var entry in table)
            {
                Entry current = entry;
                while (current != null)
                {
                    if (current.Value == null && value == null)
                        return true;
                    if (current.Value != null && current.Value.Equals(value))
                        return true;
                    current = current.Next;
                }
            }
            return false;
        }

        public HashSet<KeyValuePair<K, V>> EntrySet()
        {
            var set = new HashSet<KeyValuePair<K, V>>();
            foreach (var entry in table)
            {
                Entry current = entry;
                while (current != null)
                {
                    set.Add(new KeyValuePair<K, V>(current.Key, current.Value));
                    current = current.Next;
                }
            }
            return set;
        }

        public V Get(object key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            int index = GetIndex(key);
            Entry current = table[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                    return current.Value;
                current = current.Next;
            }
            return default(V);
        }

        public bool IsEmpty()
        {
            return size == 0;
        }

        public HashSet<K> KeySet()
        {
            var set = new HashSet<K>();
            foreach (var entry in table)
            {
                Entry current = entry;
                while (current != null)
                {
                    set.Add(current.Key);
                    current = current.Next;
                }
            }
            return set;
        }

        public void Put(K key, V value)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            if (size >= table.Length * loadFactor)
                Resize();

            int index = GetIndex(key);
            Entry current = table[index];

            if (current == null)
            {
                table[index] = new Entry(key, value);
                size++;
                return;
            }

            while (true)
            {
                if (current.Key.Equals(key))
                {
                    current.Value = value;
                    return;
                }
                if (current.Next == null)
                    break;
                current = current.Next;
            }

            current.Next = new Entry(key, value);
            size++;
        }

        private void Resize()
        {
            int newCapacity = table.Length * 2;
            Entry[] newTable = new Entry[newCapacity];

            foreach (var entry in table)
            {
                Entry current = entry;
                while (current != null)
                {
                    Entry next = current.Next;
                    int newIndex = Math.Abs(current.Key.GetHashCode()) % newCapacity;
                    current.Next = newTable[newIndex];
                    newTable[newIndex] = current;
                    current = next;
                }
            }

            table = newTable;
        }

        public bool Remove(object key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            int index = GetIndex(key);
            Entry current = table[index];
            Entry prev = null;

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    if (prev == null)
                        table[index] = current.Next;
                    else
                        prev.Next = current.Next;
                    size--;
                    return true;
                }
                prev = current;
                current = current.Next;
            }
            return false;
        }

        public int Size()
        {
            return size;
        }

        public int Capacity()
        {
            return table.Length;
        }

        public IEnumerator<KeyValuePair<K, V>> GetEnumerator()
        {
            foreach (var entry in table)
            {
                Entry current = entry;
                while (current != null)
                {
                    yield return new KeyValuePair<K, V>(current.Key, current.Value);
                    current = current.Next;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            var entries = new List<string>();
            foreach (var entry in this)
            {
                entries.Add($"{entry.Key}={entry.Value}");
            }
            return "{" + string.Join(", ", entries) + "}";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Тестирование MyHashMap\n");

            Console.WriteLine("1. Конструкторы:");
            var map1 = new MyHashMap<string, int>();
            var map2 = new MyHashMap<string, int>(10);
            var map3 = new MyHashMap<string, int>(8, 0.5f);
            Console.WriteLine($"   map1: ёмкость={map1.Capacity()}, loadFactor=0.75");
            Console.WriteLine($"   map2: ёмкость={map2.Capacity()}, loadFactor=0.75");
            Console.WriteLine($"   map3: ёмкость={map3.Capacity()}, loadFactor=0.5\n");

            var map = new MyHashMap<string, int>();

            Console.WriteLine($"2. IsEmpty (пустое): {map.IsEmpty()}\n");

            Console.WriteLine("3. Put (добавление):");
            map.Put("один", 1);
            map.Put("два", 2);
            map.Put("три", 3);
            Console.WriteLine($"   {map}\n");
            Console.WriteLine($"4. Size: {map.Size()}\n");
            Console.WriteLine("5. Get:");
            Console.WriteLine($"   Get(\"два\"): {map.Get("два")}");
            Console.WriteLine($"   Get(\"пять\"): {map.Get("пять")}\n");
            Console.WriteLine("6. ContainsKey:");
            Console.WriteLine($"   Содержит ключ \"два\": {map.ContainsKey("два")}");
            Console.WriteLine($"   Содержит ключ \"пять\": {map.ContainsKey("пять")}\n");
            Console.WriteLine("7. ContainsValue:");
            Console.WriteLine($"   Содержит значение 2: {map.ContainsValue(2)}");
            Console.WriteLine($"   Содержит значение 5: {map.ContainsValue(5)}\n");
            Console.WriteLine("8. KeySet:");
            var keys = map.KeySet();
            Console.WriteLine($"   {string.Join(", ", keys)}\n");
            Console.WriteLine("9. EntrySet:");
            var entries = map.EntrySet();
            Console.WriteLine($"   {string.Join(", ", entries.Select(e => $"{e.Key}={e.Value}"))}\n");
            Console.WriteLine("10. Remove:");
            Console.WriteLine($"   До удаления: {map}");
            map.Remove("два");
            Console.WriteLine($"   После удаления 'два': {map}");
            Console.WriteLine($"   Удаление несуществующего 'пять': {map.Remove("пять")}\n");
            Console.WriteLine("11. Put (обновление):");
            map.Put("один", 100);
            Console.WriteLine($"   После обновления 'один': {map}\n");
            Console.WriteLine("12. Clear:");
            map.Clear();
            Console.WriteLine($"   После очистки: {map}, размер={map.Size()}, пусто? {map.IsEmpty()}\n");
            Console.WriteLine("13. Работа с null значением:");
            map.Put("nullKey", default(int));
            Console.WriteLine($"   {map}");
            Console.WriteLine($"   ContainsValue(0): {map.ContainsValue(0)}\n");
            Console.ReadKey();
        }
    }
}
