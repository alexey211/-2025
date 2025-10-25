using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4Work.CollectionGenericObjects
{
    /// <summary>
    /// Параметризованный набор объектов
    /// </summary>
    /// <typeparam name="T">Параметр: ограничение - ссылочный тип</typeparam>
    public class MassiveGenericObjects<T> : ICollectionGenericObjects<T>
    where T : class
    {
        /// <summary>
        /// Массив объектов, которые храним
        /// </summary>
        private T?[] _collection;
        public int Count => _collection.Length;
        public int SetMaxCount
        {
            set
            {
                if (value > 0)
                {
                    if (_collection.Length > 0)
                    {
                        Array.Resize(ref _collection, value);
                    }
                    else
                    {
                        _collection = new T?[value];
                    }
                }
            }
        }
        /// <summary>
        /// Конструктор
        /// </summary>
        public MassiveGenericObjects()
        {
            _collection = Array.Empty<T?>();
        }

        public T? Get(int position)
        {
            if (position < 0 || position >= _collection.Length)
                return null;
            return _collection[position];
        }

        public bool Insert(T obj)
        {
            for (int i = 0; i < _collection.Length; i++)
            {
                if (_collection[i] == null)
                {
                    _collection[i] = obj;
                    return true;
                }
            }
            return false; // нет места
        }

        public bool Insert(T obj, int position)
        {
            if (position < 0 || position >= _collection.Length)
                return false;

            if (_collection[position] == null)
            {
                _collection[position] = obj;
                return true;
            }

            // ищем вправо
            for (int i = position + 1; i < _collection.Length; i++)
                if (_collection[i] == null) { _collection[i] = obj; return true; }

            // ищем влево
            for (int i = position - 1; i >= 0; i--)
                if (_collection[i] == null) { _collection[i] = obj; return true; }

            return false;
        }

        public bool Remove(int position)
        {
            if (position < 0 || position >= _collection.Length)
                return false;

            _collection[position] = null;
            return true;
        }



    }
}
