using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab4Work.CollectionGenericObjects;

namespace Lab4Work.CollectionGenericObjects
{

    /// <summary>
    /// Параметризованный набор объектов
    /// </summary>
    /// <typeparam name="T">Параметр: ограничение - ссылочный тип</typeparam>
    public class ListGenericObjects<T> : ICollectionGenericObjects<T>
    where T : class
    {
        /// <summary>
        /// Список объектов, которые храним
        /// </summary>
        private readonly List<T?> _collection;

        /// <summary>
        /// Максимально допустимое число объектов в списке
        /// </summary>
        private int _maxCount;
        public int Count => _collection.Count;
        public int SetMaxCount { set { if (value > 0) { _maxCount = value; } } }

        /// <summary>
        /// Конструктор
        /// </summary>
        public ListGenericObjects()
        {
            _collection = new();
        }
        public T? Get(int position)
        {
            // TODO проверка позиции
            return _collection[position];
        }
        public bool Insert(T obj)
        {
            // TODO проверка, что не превышено максимальное количество элементов
            // TODO вставка в конец набора
            return true;
        }
        public bool Insert(T obj, int position)
        {
            // TODO проверка, что не превышено максимальное количество элементов
            // TODO проверка позиции
            // TODO вставка по позиции
            return true;
        }
        public bool Remove(int position)
        {
            // TODO проверка позиции
            // TODO удаление объекта из списка
            return true;
        }
    }
}
