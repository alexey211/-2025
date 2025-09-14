using System;
using System.Drawing;
using Lab2Work.Entities;

namespace Lab2Work.Drawnings
{
    /// <summary>
    /// Класс для прорисовки уборочной машины (наследник DrawningMachine)
    /// </summary>
    public class DrawningCleaningMachine : DrawningMachine
    {
        private bool _hasWaterTank;
        private bool _hasSweepingBrush;

        /// <summary>
        /// Класс-сущность
        /// </summary>
        public EntityCleaningMachine? EntityCleaningMachine { get; private set; }

        // Параметры позиции
        private int? _startPosX;
        private int? _startPosY;

        // Размеры прорисовки
        private readonly int _drawningCleaningMachineWidth = 150;
        private readonly int _drawningCleaningMachineHeight = 60;

        /// <summary>
        /// Конструктор
        /// </summary>
        public DrawningCleaningMachine(
            int speed,
            double weight,
            Color bodyColor,
            Color additionalColor,
            bool waterTank,
            bool sweepingBrush
        ) : base(150, 60) // размеры базового объекта
        {
            EntityCleaningMachine = new EntityCleaningMachine(
                speed,
                weight,
                bodyColor,
                additionalColor,
                waterTank,
                sweepingBrush
            );

            // Сохраняем признаки в поля
            _hasWaterTank = waterTank;
            _hasSweepingBrush = sweepingBrush;
        }

        /// <summary>
        /// Устанавливает позицию прорисовки
        /// </summary>
        public new void SetPosition(int x, int y)
        {
            _startPosX = x;
            _startPosY = y;
        }

        /// <summary>
        /// Прорисовка уборочной машины
        /// </summary>
        public override void DrawTransport(Graphics g)
        {
            if (EntityCleaningMachine == null || !_startPosX.HasValue || !_startPosY.HasValue)
                return;

            Pen pen = new(Color.Black);
            Brush brBlack = new SolidBrush(Color.Black);

            // Рама
            g.DrawRectangle(pen, _startPosX.Value + 7, _startPosY.Value + 7, _drawningCleaningMachineWidth, 19);
            g.FillRectangle(brBlack, _startPosX.Value + 7, _startPosY.Value + 7, _drawningCleaningMachineWidth, 19);

            // Кабина
            Brush brGray = new SolidBrush(Color.Gray);
            g.DrawRectangle(pen, _startPosX.Value + 112, _startPosY.Value - 30, 45, 35);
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

            // Подметательная щётка
            if (_hasSweepingBrush)
            {
                Brush brBrown = new SolidBrush(Color.Brown);
                g.DrawRectangle(pen, _startPosX.Value + 70, _startPosY.Value + 25, 80, 10);
                g.FillRectangle(brBrown, _startPosX.Value + 70, _startPosY.Value + 25, 80, 10);
            }
        }
    }
}
