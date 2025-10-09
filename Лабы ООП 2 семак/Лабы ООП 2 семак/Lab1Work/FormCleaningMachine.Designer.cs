namespace Lab1Work
{
    partial class FormCleaningMachine
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBoxCleaningMachine = new PictureBox();
            buttonCreate = new Button();
            buttonLeft = new Button();
            buttonUp = new Button();
            buttonDown = new Button();
            buttonRight = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCleaningMachine).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxCleaningMachine
            // 
            pictureBoxCleaningMachine.Dock = DockStyle.Fill;
            pictureBoxCleaningMachine.Location = new Point(0, 0);
            pictureBoxCleaningMachine.Margin = new Padding(2, 2, 2, 2);
            pictureBoxCleaningMachine.Name = "pictureBoxCleaningMachine";
            pictureBoxCleaningMachine.Size = new Size(959, 449);
            pictureBoxCleaningMachine.TabIndex = 0;
            pictureBoxCleaningMachine.TabStop = false;
            // 
            // buttonCreate
            // 
            buttonCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreate.Location = new Point(11, 402);
            buttonCreate.Margin = new Padding(2, 2, 2, 2);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(115, 36);
            buttonCreate.TabIndex = 1;
            buttonCreate.Text = "Создать";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += ButtonCreate_Click;
            // 
            // buttonLeft
            // 
            buttonLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonLeft.BackgroundImage = Properties.Resources.arrowLeft;
            buttonLeft.BackgroundImageLayout = ImageLayout.Stretch;
            buttonLeft.Location = new Point(823, 408);
            buttonLeft.Margin = new Padding(2, 2, 2, 2);
            buttonLeft.Name = "buttonLeft";
            buttonLeft.Size = new Size(35, 30);
            buttonLeft.TabIndex = 2;
            buttonLeft.UseVisualStyleBackColor = true;
            buttonLeft.Click += ButtonMove_Click;
            // 
            // buttonUp
            // 
            buttonUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonUp.BackgroundImage = Properties.Resources.arrowUp;
            buttonUp.BackgroundImageLayout = ImageLayout.Stretch;
            buttonUp.Location = new Point(862, 374);
            buttonUp.Margin = new Padding(2, 2, 2, 2);
            buttonUp.Name = "buttonUp";
            buttonUp.Size = new Size(35, 30);
            buttonUp.TabIndex = 3;
            buttonUp.UseVisualStyleBackColor = true;
            buttonUp.Click += ButtonMove_Click;
            // 
            // buttonDown
            // 
            buttonDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDown.BackgroundImage = Properties.Resources.arrowDown;
            buttonDown.BackgroundImageLayout = ImageLayout.Stretch;
            buttonDown.Location = new Point(862, 408);
            buttonDown.Margin = new Padding(2, 2, 2, 2);
            buttonDown.Name = "buttonDown";
            buttonDown.Size = new Size(35, 30);
            buttonDown.TabIndex = 4;
            buttonDown.UseVisualStyleBackColor = true;
            buttonDown.Click += ButtonMove_Click;
            // 
            // buttonRight
            // 
            buttonRight.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonRight.BackgroundImage = Properties.Resources.arrowRight;
            buttonRight.BackgroundImageLayout = ImageLayout.Stretch;
            buttonRight.Location = new Point(901, 408);
            buttonRight.Margin = new Padding(2, 2, 2, 2);
            buttonRight.Name = "buttonRight";
            buttonRight.Size = new Size(35, 30);
            buttonRight.TabIndex = 5;
            buttonRight.UseVisualStyleBackColor = true;
            buttonRight.Click += ButtonMove_Click;
            // 
            // FormCleaningMachine
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(959, 449);
            Controls.Add(buttonRight);
            Controls.Add(buttonDown);
            Controls.Add(buttonUp);
            Controls.Add(buttonLeft);
            Controls.Add(buttonCreate);
            Controls.Add(pictureBoxCleaningMachine);
            Margin = new Padding(2, 2, 2, 2);
            Name = "FormCleaningMachine";
            Text = "Очистительная машина";
            ((System.ComponentModel.ISupportInitialize)pictureBoxCleaningMachine).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxCleaningMachine;
        private Button buttonCreate;
        private Button buttonLeft;
        private Button buttonUp;
        private Button buttonDown;
        private Button buttonRight;
    }
}