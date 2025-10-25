using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4Work.CollectionGenericObjects
{
    public interface ICollectionGenericObjects<T>
        where T : class
    {
        /// <summary>
        /// Количество объектов в коллекции
        /// </summary>
        int Count { get; }
        
        /// <summary>
        /// Установка максимального количества элементов
        /// </summary>
        int SetMaxCount { set; }
        
        /// <summary>
        /// Добавление объекта в коллекцию
        /// </summary>
        /// <param name="obj">Добавляемый объект</param>
        /// <returns>true - вставка прошла удачно, false - вставка не удалась</returns>
        bool Insert(T obj);
        
        /// <summary>
        /// Добавление объекта в коллекцию на конкретную позицию
        /// </summary>
        /// /// <param name="obj">Добавляемый объект</param>
        /// <param name="position">Позиция</param>
        /// <returns>true - вставка прошла удачно, false - вставка не удалась</returns>
        bool Insert(T obj, int position);
       
        /// <summary>
        /// Удаление объекта из коллекции с конкретной позиции
        /// </summary>
        /// <param name="position">Позиция</param>
        /// <returns>true - удаление прошло удачно, false - удаление не удалось</returns>
        bool Remove(int position);
        
        /// <summary>
        /// Получение объекта по позиции
        /// </summary>
        /// <param name="position">Позиция</param>
        /// <returns>Объект</returns>
        T? Get(int position);
    }
}

