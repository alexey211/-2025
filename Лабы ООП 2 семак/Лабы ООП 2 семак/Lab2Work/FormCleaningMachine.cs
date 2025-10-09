using System;
using System.Drawing;
using System.Windows.Forms;
using Lab2Work.Drawnings;
using Lab2Work.MovementStrategy;

namespace Lab2Work
{
    public partial class FormCleaningMachine : Form
    {
        /// <summary>
        /// Поле-объект для прорисовки
        /// </summary>
        private DrawningMachine? _machine;

        private AbstractStrategy? _strategy;





        public FormCleaningMachine()
        {
            InitializeComponent();
            _strategy = null;


            comboBoxStrategy.Items.Clear();
            comboBoxStrategy.Items.Add("К центру");
            comboBoxStrategy.Items.Add("К границе");
            comboBoxStrategy.SelectedIndex = -1;
        }





        private void draw()
        {
            if (_machine == null) return;

            Bitmap bmp = new(pictureBoxCleaningMachine.Width, pictureBoxCleaningMachine.Height);
            using Graphics gr = Graphics.FromImage(bmp);
            _machine.DrawTransport(gr);
            pictureBoxCleaningMachine.Image = bmp;
        }





        private void CreateObject(string type)
        {
            Random random = new();
            switch (type)
            {
                case nameof(DrawningMachine):
                    _machine = new DrawningMachine(
                        random.Next(100, 300),
                        random.Next(1000, 3000),
                        Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256))
                    );
                    break;

                case nameof(DrawningCleaningMachine):
                    _machine = new DrawningCleaningMachine(
                        random.Next(100, 300),
                        random.Next(1000, 3000),
                        Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256)),
                        Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256)),
                        Convert.ToBoolean(random.Next(0, 2)),
                        Convert.ToBoolean(random.Next(0, 2))

                    );
                    break;

                default:
                    return;
            }

            _machine.SetPictureSize(pictureBoxCleaningMachine.Width, pictureBoxCleaningMachine.Height);
            _machine.SetPosition(random.Next(10, 100), random.Next(10, 100));

            _strategy = null;
            comboBoxStrategy.Enabled = true;

            draw();
        }






        private void ButtonCreateCleaningMachine_Click(object sender, EventArgs e) =>
            CreateObject(nameof(DrawningCleaningMachine));







        private void buttonCreateMachine_Click(object sender, EventArgs e) =>
            CreateObject(nameof(DrawningMachine));







        private void ButtonMove_Click(object sender, EventArgs e)
        {
           


            if (_machine == null) return;

            string name = ((Button)sender)?.Name ?? string.Empty;
            bool result = false;

            switch (name)
            {
                case "buttonUp":
                    result = _machine.MoveTransport(DirectionType.Up);
                    break;
                case "buttonDown":
                    result = _machine.MoveTransport(DirectionType.Down);
                    break;
                case "buttonLeft":
                    result = _machine.MoveTransport(DirectionType.Left);
                    break;
                case "buttonRight":
                    result = _machine.MoveTransport(DirectionType.Right);
                    break;
            }

            if (result) draw();
        }







        private void button1_Click(object sender, EventArgs e)
        {
            if (_machine == null) return;

            if (comboBoxStrategy.Enabled)
            {
                if (comboBoxStrategy.SelectedIndex < 0)
                {
                    return;
                }

                _strategy = comboBoxStrategy.SelectedIndex switch
                {
                    0 => new MoveToCenter(),
                    1 => new MoveToBoreder(),
                    _ => null,
                };

                if (_strategy == null) return;

                _strategy.SetData(new MoveableMachine(_machine),
                    pictureBoxCleaningMachine.Width,
                    pictureBoxCleaningMachine.Height);
            }

            if (_strategy == null) return;

            comboBoxStrategy.Enabled = false;
            _strategy.MakeStep();
            draw();

            if (_strategy.GetStatus == StrategyStatus.Finish)
            {
                comboBoxStrategy.Enabled = true;
                _strategy = null;
            }
        }
    }
}
