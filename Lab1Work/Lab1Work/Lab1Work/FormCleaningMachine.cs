using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab1Work
{
    public partial class FormCleaningMachine : Form
    {
        private DrawningCleaningMachine _drawningCleaningMachine;
        public FormCleaningMachine()
        {
            InitializeComponent();
        }

        private void Draw()
        {
            if (_drawningCleaningMachine == null)
            {
                return;
            }

            Bitmap bmp = new(pictureBoxCleaningMachine.Width, pictureBoxCleaningMachine.Height);
            Graphics gr = Graphics.FromImage(bmp);
            _drawningCleaningMachine.DrawTransport(gr);
            pictureBoxCleaningMachine.Image = bmp;
        }

        private void ButtonCreate_Click(object sender, EventArgs e)
        {
            Random random = new();
            _drawningCleaningMachine = new DrawningCleaningMachine();
            _drawningCleaningMachine.Init(random.Next(100, 300), random.Next(1000, 3000),
                Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256)),
                Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256)),
                Convert.ToBoolean(random.Next(0, 2)), Convert.ToBoolean(random.Next(0, 2)));
            _drawningCleaningMachine.SetPictureSize(pictureBoxCleaningMachine.Width, pictureBoxCleaningMachine.Height);
            _drawningCleaningMachine.SetPosition(random.Next(100, 150), random.Next(100, 150));
            Draw();
        }

        private void ButtonMove_Click(object sender, EventArgs e)
        {
            if (_drawningCleaningMachine == null)
            {
                return;
            }
            string name = ((Button)sender)?.Name ?? string.Empty;
            bool result = false;
            switch (name)
            {
                case "buttonUp":
                    result = _drawningCleaningMachine.MoveTransport(DirectionType.Up);
                    break;
                case "buttonDown":
                    result = _drawningCleaningMachine.MoveTransport(DirectionType.Down);
                    break;
                case "buttonLeft":
                    result = _drawningCleaningMachine.MoveTransport(DirectionType.Left);
                    break;
                case "buttonRight":
                    result = _drawningCleaningMachine.MoveTransport(DirectionType.Right);
                    break;
            }
            if (result)
            {
                Draw();
            }
        }

    }
}
