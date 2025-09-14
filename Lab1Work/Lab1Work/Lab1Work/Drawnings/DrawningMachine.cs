using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab2Work.Entities;

namespace Lab2Work.Drawnings
{
    public class DrawningMachine
    {
        ///<summary>
        /// Класс, отвечающий за прорисовку и перемещение объекта-сущности
        /// </summary>
        public EntityMachine? EntityMachine { get; private set; }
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
        protected int? _startPosX;
        ///<summary>
        /// Верхняя координата прорисовки уборочной машины
        /// </summary>
        protected int? _startPosY;
        /// <summary>
        /// ширина прорисовки самосвала
        /// </summary>
        private readonly int _drawningMachineWidth = 110;
        /// <summary>
        /// высота прорисовки самосвала
        /// </summary>
        private readonly int _drawningMachineHeight = 58;
        /// <summary>
        /// Координаты Х
        /// </summary>
        public int? GetPosX => _startPosX;
        /// <summary>
        /// Координтаы У
        /// </summary>
        public int? GetPosY => _startPosY;
        /// <summary>
        /// Ширина объекта
        /// </summary>
        public int GetWidth => _drawningMachineWidth;
        /// <summary>
        /// Высота объекта
        /// </summary>
        public int GetHeight => _drawningMachineHeight;
        /// <summary>
        /// пустой конструктор
        /// </summary>

        /// <summary>
        /// Пустой конструктор
        /// </summary>  
        private DrawningMachine()
        {
            _pictureWidth = null;
            _pictureHeight = null;
            _startPosX = null;
            _startPosY = null;
        }
            
        ///<summary>
        /// Конструктор
        /// </summary>
        /// <param name="speed">Скорость</param>
        /// <param name="weight">Вес</param>
        /// <param name="bodyColor">Основной цвет</param>
        public DrawningMachine(int speed, double weight, Color bodyColor) : this()
        {
            EntityMachine = new EntityMachine(speed, weight, bodyColor);
        }
        ///<summary>
        /// Конструктор
        /// </summary>
        /// <param name="drawningMachineWidth">Ширина прорисовки уборочной машины</param>
        /// <param name="drawningMachineHeight">Высота прорисовки уборочной машины</param>
        protected DrawningMachine(int drawningMachineWidth, int drawningMachineHeight) : this()
        {
            _drawningMachineWidth = drawningMachineWidth;
            _drawningMachineHeight = drawningMachineHeight;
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
            if (EntityMachine == null || !_startPosX.HasValue || !_startPosY.HasValue)
            {
                return false;
            }

            switch (direction)
            {
                // Влево
                case DirectionType.Left:
                    if (_startPosX.Value - EntityMachine.Step > 0)
                    {
                        _startPosX -= (int)EntityMachine.Step;
                    }
                    return true;

                    // Вверх
                case DirectionType.Up:
                    if (_startPosY.Value - EntityMachine.Step >= 40)
                        {
                            _startPosY -= (int)EntityMachine.Step;
                        }
                    return true;


                    // Вправо
                case DirectionType.Right:
                    if (_startPosX.Value + EntityMachine.Step + _drawningMachineWidth <= _pictureWidth.Value)
                    {
                        _startPosX += (int)EntityMachine.Step;
                    }
                    return true;

                    // Вниз
                case DirectionType.Down:
                    if (_startPosY.Value + EntityMachine.Step + _drawningMachineHeight <= _pictureHeight.Value)
                    {
                        _startPosY += (int)EntityMachine.Step;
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

            public virtual void DrawTransport(Graphics g)
            {
                if (EntityMachine == null || !_startPosX.HasValue || !_startPosY.HasValue)
                {
                    return;
                }
                Pen pen = new(Color.Black);

                // Рама
                Brush brBlack = new SolidBrush(Color.Black);
                g.DrawRectangle(pen, _startPosX.Value + 7, _startPosY.Value + 7, 150, 19);
                g.FillRectangle(brBlack, _startPosX.Value + 7, _startPosY.Value + 7, 150, 19);

                // Кабина
                g.DrawRectangle(pen, _startPosX.Value + 112, _startPosY.Value - 30, 45, 35);
                Brush brGray = new SolidBrush(Color.Gray);
                g.FillRectangle(brGray, _startPosX.Value + 112, _startPosY.Value - 30, 45, 35);

                // Колеса
                g.FillEllipse(brBlack, _startPosX.Value + 5, _startPosY.Value + 26, 30, 30);
                g.FillEllipse(brBlack, _startPosX.Value + 125, _startPosY.Value + 26, 30, 30);
                g.FillEllipse(brBlack, _startPosX.Value + 40, _startPosY.Value + 26, 30, 30);

                //if (_hasSweepingBrush)
                //{
                //    Brush brBrown = new SolidBrush(Color.Brown);
                //    g.DrawRectangle(pen, _startPosX.Value + 70, _startPosY.Value + 25, 80, 10);
                //    g.FillRectangle(brBrown, _startPosX.Value + 70, _startPosY.Value + 25, 80, 10);
                //}



            }
        }
    }

