using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab1Work;

namespace Lab1Work
{
    ///<summary>
    /// Класс, отвечающий за прорисовку и перемещение объекта-сущности
    /// </summary>
    /// 
    

    public class DrawningCleaningMachine
    {

        private bool _hasWaterTank;
        private bool _hasSweepingBrush;

        ///<summary>
        /// Класс-сущность
        /// </summary>
        public EntityCleaningMachine? EntityCleaningMachine { get; private set; }
        ///<summary>
        /// Ширина окна
        /// </summary>
        private int? _pictureWidth;
        ///<summary>
        /// Высота окна
        /// </summary>
        private int? _pictureHeight;
        ///<summary>
        /// Левая координата прорисовки уборочной машины
        /// </summary>
        private int? _startPosX;
        ///<summary>
        /// Верхняя координата прорисовки уборочной машины
        /// </summary>
        private int? _startPosY;
        ///<summary>
        /// Ширина прорисовки уборочной машины
        /// </summary>
        private readonly int _drawningCleaningMachineWidth = 150;
        ///<summary>
        /// Высота прорисовки уборочной машины
        /// </summary>
        private readonly int _drawningCleaningMachineHeight = 60;
        ///<summary>
        /// Инициализация свойств
        /// </summary>
        /// <param name="speed">Скорость</param>
        /// <param name="weight">Вес</param>
        /// <param name="bodyColor">Основной цвет</param>
        /// <param name="additionalColor">Дополнительный цвет</param>
        /// <param name="waterTank">Признак наличия бака под воду</param>
        /// <param name="sweepingBrush">Признак наличия подметательной щетки</param>
        public void Init(int speed, double weight, Color bodyColor, Color additionalColor, bool waterTank, bool sweepingBrush)
        {
            EntityCleaningMachine = new EntityCleaningMachine();
            EntityCleaningMachine.Init(speed, weight, bodyColor, additionalColor, waterTank, sweepingBrush);
            _pictureWidth = null;
            _pictureHeight = null;
            _startPosX = null;
            _startPosY = null;
            _hasWaterTank = waterTank; 
            _hasSweepingBrush = sweepingBrush;  
        }
        ///<summary>
        /// Установка границ поля
        ///</summary>
        ///<param name="width">Ширина поля</param>
        ///<param name="height">Высота поля</param>
        ///<returns>true - границы заданы, false - проверка не пройдена, нельзя разместить объект в этих размерах</returns>
            
        public bool SetPictureSize(int width, int height)
        {
            _pictureWidth = width;
            _pictureHeight = height;
            return true;
        }
        ///<summary>
        /// Установка позиции
        ///</summary>
        ///<param name="x">Координата X</param>
        ///<param name="y">Координата Y</param>
        public void SetPosition(int x, int y)
        {
            if (!_pictureHeight.HasValue || !_pictureWidth.HasValue)
            {
                return;
            }
            _startPosX = x;
            _startPosY = y;
        }
        ///<summary>
        /// Изменение направления перемещения
        /// </summary>
        /// <param name="direction">Направление</param>
        /// <returns>true - перемещение выполнено, false - перемещение невозможно</returns>

        public bool MoveTransport(DirectionType direction)
        {
            if (EntityCleaningMachine == null || !_startPosX.HasValue || !_startPosY.HasValue)
            {
                return false;
            }

            switch (direction)
            {
                // Влево
                case DirectionType.Left:
                    if (_startPosX.Value - EntityCleaningMachine.Step > 0)
                    {
                        _startPosX -= (int)EntityCleaningMachine.Step;
                    }
                    return true;

                // Вверх
                case DirectionType.Up:
                    if (_startPosY.Value - EntityCleaningMachine.Step >= 40) 
                    {
                        _startPosY -= (int)EntityCleaningMachine.Step;
                    }
                    return true;


                // Вправо
                case DirectionType.Right:
                    if (_startPosX.Value + EntityCleaningMachine.Step + _drawningCleaningMachineWidth <= _pictureWidth.Value)
                    {
                        _startPosX += (int)EntityCleaningMachine.Step;
                    }
                    return true;

                // Вниз
                case DirectionType.Down:
                    if (_startPosY.Value + EntityCleaningMachine.Step + _drawningCleaningMachineHeight <= _pictureHeight.Value)
                    {
                        _startPosY += (int)EntityCleaningMachine.Step;
                    }
                    return true;

                default:
                    return false;
            }
        }
    
        /// <summary>
        /// Прорисовка объекта
        /// </summary>
        /// <param name="g"></param>

        public void DrawTransport(Graphics g)
        {
            if (EntityCleaningMachine == null || !_startPosX.HasValue || !_startPosY.HasValue)
            {
                return;
            }
            Pen pen = new(Color.Black);
            Brush additionalBrush = new SolidBrush(EntityCleaningMachine.BodyColor);

            // Рама
            Brush brBlack = new SolidBrush(Color.Black);
            g.DrawRectangle(pen, _startPosX.Value + 7, _startPosY.Value + 7, 150, 19);
            g.FillRectangle(brBlack, _startPosX.Value + 7, _startPosY.Value + 7, 150, 19);

            // Кабина
            g.DrawRectangle(pen, _startPosX.Value + 112, _startPosY.Value - 30, 45, 35);
            Brush brGray = new SolidBrush(Color.Gray);
            g.FillRectangle(brGray, _startPosX.Value + 112, _startPosY.Value - 30, 45, 35);

            // Бак для воды
            if (_hasWaterTank)
            {
                Brush brOrange = new SolidBrush(Color.Orange);
                g.DrawRectangle(pen, _startPosX.Value + 20, _startPosY.Value - 40, 90, 50);
                g.FillRectangle(brOrange, _startPosX.Value + 20, _startPosY.Value - 40, 90, 50);
            }


            // Колеса
            g.FillEllipse(brBlack, _startPosX.Value + 5, _startPosY.Value + 26, 30, 30);
            g.FillEllipse(brBlack, _startPosX.Value + 125, _startPosY.Value + 26, 30, 30);
            g.FillEllipse(brBlack, _startPosX.Value + 40, _startPosY.Value + 26, 30, 30);

            if (_hasSweepingBrush)
            {
                Brush brBrown = new SolidBrush(Color.Brown);
                g.DrawRectangle(pen, _startPosX.Value + 70, _startPosY.Value + 25, 80, 10);
                g.FillRectangle(brBrown, _startPosX.Value + 70, _startPosY.Value + 25, 80, 10);
            }



        }

    }

}

