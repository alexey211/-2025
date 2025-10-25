using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab4Work.Drawnings;

namespace Lab4Work.MovementStrategy
{
    public class MoveableMachine : IMovableObject
    {
        /// <summary>
        /// Поле-объект класса DrawningMachine из его наследника
        /// </summary>
        private readonly DrawningMachine? _machine = null;
        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="machine">Объект класса DrawningMachine</param>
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
        public int GetStep => (int)(DrawningMachine?.EntityMachine?.Step ?? 0);

        public DrawningMachine? DrawningMachine { get => _machine; set => DrawningMachine = value; }

        public bool TryMoveObject(MovementDirection direction)
        {
            if (DrawningMachine == null || DrawningMachine.EntityMachine == null)
            {
                return false;
            }
            return DrawningMachine.MoveTransport(GetDirectionType(direction));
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
