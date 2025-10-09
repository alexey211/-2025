using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace Lab3Work.Entities;
public class EntityCleaningMachine : EntityMachine
{
    /// <summary>
    /// Дополнительный цвет ( для опциональных элементов)
    /// </summary>
    public Color Additionalcolor { get; private set; }
    /// <summary>
    /// Признак наличия бака для воды
    /// </summary>
    public bool WaterTank { get; private set; }
    /// <summary>
    /// Признак (опция) наличия подметательной щетки
    /// </summary>
    public bool SweeperBrush { get; private set; }
    /// <summary>
    /// Инициализация полей объекта-класса спортивного автомобиля
    /// </summary>
    /// <param name="speed">Скорость</param>
    /// <param name="weight">Вес автомобиля</param>
    /// <param name="bodyColor">Основной цвет</param>
    /// <param name="bodyColor">Основной цвет</param>
    /// <param name="additionalColor">Дополнительный цвет</param>
    /// <param name="waterTank">Признак наличия бака с водой</param>
    /// <param name="sweeperBrush">Признак наличия подметательной щетки</param>
    public EntityCleaningMachine(int speed, double weight, Color bodyColor, Color additionalcolor, bool waterTank, bool sweeperBrush) : base(speed, weight, bodyColor)
    {
        Additionalcolor = additionalcolor;
        WaterTank = waterTank;
        SweeperBrush = sweeperBrush;
    }
}
