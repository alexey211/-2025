using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3Work.MovementStrategy
{
    public interface IMovableObject
        {
            ObjectParameters? GetObjectPosition { get; }
            /// <summary>
            /// Шаг объекта
            /// </summary>
            int GetStep { get; }
            /// <summary>
            /// Попытка переместить объект в указанном направлении
            /// </summary>
            /// <param name="direction"></param>
            /// <returns></returns>
            bool TryMoveObject(MovementDirection direction);
        }
    
}
