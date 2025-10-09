using System;
using System.Drawing;
using System.Windows.Forms;
using Lab3Work.Drawnings;
using Lab3Work.MovementStrategy;

namespace Lab3Work
{
    /// <summary>
    /// Форма работы с объектом "Уборочная машина"
    /// </summary>
    public partial class FormCleaningMachine : Form
    {
        /// <summary>
        /// Поле-объект для прорисовки объекта
        /// </summary>
        private DrawningMachine? _drawningMachine;
        /// <summary>
        /// Стратегия перемещения
        /// </summary>
        private AbstractStrategy? _strategy;
        /// <summary>
        /// Получение объекта
        /// </summary>
        public DrawningMachine SetMachine
        {
            set
            {
                _drawningMachine = value;
                _drawningMachine.SetPictureSize(pictureBoxCleaningMachine.Width, pictureBoxCleaningMachine.Height);
                comboBoxStrategy.Enabled = true;
                _strategy = null;
                Draw();
            }
        }
        /// <summary>
        /// Конструктор формы
        /// </summary>
        public FormCleaningMachine()
        {
            InitializeComponent();
            _strategy = null;
        }
        /// <summary>
        /// Метод прорисовки машины
        /// </summary>
        private void Draw()
        {
            if (_drawningMachine == null)
            {
                return;
            }
            Bitmap bmp = new(pictureBoxCleaningMachine.Width, pictureBoxCleaningMachine.Height);
            Graphics gr = Graphics.FromImage(bmp);
            _drawningMachine.DrawTransport(gr);
            pictureBoxCleaningMachine.Image = bmp;
        }
        /// <summary>
        /// Перемещение объекта по форме (нажатие кнопок навигации)
        /// </summary>
        /// /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonMove_Click(object sender, EventArgs e)
        {
            if (_drawningMachine == null)
            {
                return;
            }
            string name = ((Button)sender)?.Name ?? string.Empty;
            bool result = false;
            switch (name)
            {
                case "buttonUp":
                    result = _drawningMachine.MoveTransport(DirectionType.Up);
                    break;
                case "buttonDown":
                    result = _drawningMachine.MoveTransport(DirectionType.Down);
                    break;
                case "buttonLeft":
                    result = _drawningMachine.MoveTransport(DirectionType.Left);
                    break;
                case "buttonRight":
                    result = _drawningMachine.MoveTransport(DirectionType.Right);
                    break;
            }
            if (result)
            {
                Draw();
            }
        }
        /// <summary>
        /// Обработка нажатия кнопки "Шаг"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonStrategyStep_Click(object sender, EventArgs e)
        {
            if (_drawningMachine == null)
            {
                return;
            }
            if (comboBoxStrategy.Enabled)
            {
                _strategy = comboBoxStrategy.SelectedIndex switch
                {
                    0 => new MoveToCenter(),
                    1 => new MoveToBoreder(),
                    _ => null,
                };
                if (_strategy == null)
                {
                    return;
                }
                _strategy.SetData(new MoveableMachine(_drawningMachine), pictureBoxCleaningMachine.Width, pictureBoxCleaningMachine.Height);
            }
            if (_strategy == null)
            {
                return;
            }
            comboBoxStrategy.Enabled = false;
            _strategy.MakeStep();
            Draw();
            if (_strategy.GetStatus == StrategyStatus.Finish)
            {
                comboBoxStrategy.Enabled = true;
                _strategy = null;
            }
        }
    }
}
