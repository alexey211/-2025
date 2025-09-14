using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab2Work.Drawnings;

namespace Lab2Work.MovementStrategy
{
    public class MoveableMachine : IMovableObject
    {
        /// <summary>
        /// Поле-объект класса DrawningTruck из его наследника
        /// </summary>
        private readonly DrawningMachine? _machine = null;
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="machine">Объект класса DrawningTruck</param>
        public MoveableMachine(DrawningMachine drawningmachine)
        {
            _machine = drawningmachine;
        }
        public ObjectParameters? GetObjectPosition
        {
            get
            {
                if (_machine == null || _machine.EntityMachine == null || !_machine.GetPosX.HasValue || !_machine.GetPosY.HasValue)
                {
                    return null;
                }
                return new ObjectParameters(_machine.GetPosX.Value, _machine.GetPosY.Value, _machine.GetWidth, _machine.GetHeight);
            }
        }
        public int GetStep => (int)(DrawningTruck?.EntityMachine?.Step ?? 0);

        public DrawningMachine? DrawningTruck { get => _machine; set => DrawningTruck = value; }

        public bool TryMoveObject(MovementDirection direction)
        {
            if (DrawningTruck == null || DrawningTruck.EntityMachine == null)
            {
                return false;
            }
            return DrawningTruck.MoveTransport(GetDirectionType(direction));
        }
        /// <summary>
        /// Конвертация из MovementDirection в DirectionType
        /// </summary>
        /// <param name="direction">MovementDirection</param>
        /// <returns>DirectionType</returns>
        private static DirectionType GetDirectionType(MovementDirection direction)
        {
            return direction switch
            {
                MovementDirection.Left => DirectionType.Left,
                MovementDirection.Right => DirectionType.Right,
                MovementDirection.Up => DirectionType.Up,
                MovementDirection.Down => DirectionType.Down,
                _ => DirectionType.Unknow,
            };
        }
    }
}
