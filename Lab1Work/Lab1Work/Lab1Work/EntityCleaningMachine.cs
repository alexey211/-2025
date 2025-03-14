using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace Lab1Work;
public class EntityCleaningMachine
{
    /// <summary>
    /// Скорость
    /// </summary>
    public int Speed { get; private set; }
    /// <summary>
    /// Вес
    /// </summary>
    public double Weight { get; private set; }
    /// <summary>
    /// Основной цвет
    /// </summary>
    public Color BodyColor { get; private set; }
    /// <summary>
    /// Признак (опция) наличия бака с водой
    /// </summary>
    public bool WaterTank { get; private set; }
    /// <summary>
    /// Признак (опция) наличия подметательной щетки
    /// </summary>
    public bool SweeperBrush { get; private set; }
    /// <summary>
    /// Шаг перемещения грузовика
    /// </summary>
    public double Step => Speed * 100 / Weight;
    /// <summary>
    /// Инициализация полей объекта-класса спортивного автомобиля
    /// </summary>
    /// <param name="speed">Скорость</param>
    /// <param name="weight">Вес автомобиля</param>
    /// <param name="bodyColor">Основной цвет</param>
    /// <param name="additionalColor">Дополнительный цвет</param>
    /// <param name="waterTank">Признак наличия бака с водой</param>
    /// <param name="sweeperBrush">Признак наличия подметательной щетки</param>
    public void Init(int speed, double weight, Color bodyColor, Color additionalColor, bool waterTank, bool sweeperBrush) 
    {
        Speed = speed;
        Weight = weight;
        BodyColor = bodyColor;
        WaterTank = waterTank;
        SweeperBrush = sweeperBrush;
    }
}
