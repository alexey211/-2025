using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2Work.MovementStrategy
{
    public enum StrategyStatus
    {
        /// <summary>
        /// Все готово к началу
        /// </summary>
        NotInit,
        /// <summary>
        /// Выполняется
        /// </summary>
        InProgress,
        // Завершена
        Finish
    }
}
