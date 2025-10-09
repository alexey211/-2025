namespace Lab2Work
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
            buttonCreateMachine = new Button();
            buttonLeft = new Button();
            buttonUp = new Button();
            buttonDown = new Button();
            buttonRight = new Button();
            ButtonCreateCleaningMachine = new Button();
            comboBoxStrategy = new ComboBox();
            buttonStrategyStep = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCleaningMachine).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxCleaningMachine
            // 
            pictureBoxCleaningMachine.Dock = DockStyle.Fill;
            pictureBoxCleaningMachine.Location = new Point(0, 0);
            pictureBoxCleaningMachine.Margin = new Padding(2);
            pictureBoxCleaningMachine.Name = "pictureBoxCleaningMachine";
            pictureBoxCleaningMachine.Size = new Size(865, 457);
            pictureBoxCleaningMachine.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxCleaningMachine.TabIndex = 0;
            pictureBoxCleaningMachine.TabStop = false;
            // 
            // buttonCreateMachine
            // 
            buttonCreateMachine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreateMachine.Location = new Point(275, 417);
            buttonCreateMachine.Margin = new Padding(2);
            buttonCreateMachine.Name = "buttonCreateMachine";
            buttonCreateMachine.Size = new Size(248, 30);
            buttonCreateMachine.TabIndex = 6;
            buttonCreateMachine.Text = "Создать машину";
            buttonCreateMachine.UseVisualStyleBackColor = true;
            buttonCreateMachine.Click += buttonCreateMachine_Click;
            // 
            // buttonLeft
            // 
            buttonLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonLeft.BackgroundImage = Properties.Resources.arrowLeft;
            buttonLeft.BackgroundImageLayout = ImageLayout.Stretch;
            buttonLeft.Location = new Point(741, 418);
            buttonLeft.Margin = new Padding(2);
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
            buttonUp.Location = new Point(780, 384);
            buttonUp.Margin = new Padding(2);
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
            buttonDown.Location = new Point(780, 418);
            buttonDown.Margin = new Padding(2);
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
            buttonRight.Location = new Point(819, 417);
            buttonRight.Margin = new Padding(2);
            buttonRight.Name = "buttonRight";
            buttonRight.Size = new Size(35, 30);
            buttonRight.TabIndex = 5;
            buttonRight.UseVisualStyleBackColor = true;
            buttonRight.Click += ButtonMove_Click;
            // 
            // buttonCreateCleaningMachine
            // 
            ButtonCreateCleaningMachine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ButtonCreateCleaningMachine.Location = new Point(8, 418);
            ButtonCreateCleaningMachine.Margin = new Padding(2);
            ButtonCreateCleaningMachine.Name = "buttonCreateCleaningMachine";
            ButtonCreateCleaningMachine.Size = new Size(248, 29);
            ButtonCreateCleaningMachine.TabIndex = 1;
            ButtonCreateCleaningMachine.Text = "Создать уборочную машину";
            ButtonCreateCleaningMachine.UseVisualStyleBackColor = true;
            ButtonCreateCleaningMachine.Click += ButtonCreateCleaningMachine_Click;
            // 
            // comboBoxStrategy
            // 
            comboBoxStrategy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBoxStrategy.FormattingEnabled = true;
            comboBoxStrategy.Items.AddRange(new object[] { "К центру ", "К краю" });
            comboBoxStrategy.Location = new Point(724, 10);
            comboBoxStrategy.Margin = new Padding(1);
            comboBoxStrategy.Name = "comboBoxStrategy";
            comboBoxStrategy.Size = new Size(131, 23);
            comboBoxStrategy.TabIndex = 7;
            // 
            // buttonStrategyStep
            // 
            buttonStrategyStep.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonStrategyStep.Location = new Point(725, 45);
            buttonStrategyStep.Margin = new Padding(2);
            buttonStrategyStep.Name = "buttonStrategyStep";
            buttonStrategyStep.Size = new Size(130, 22);
            buttonStrategyStep.TabIndex = 8;
            buttonStrategyStep.Text = "Шаг";
            buttonStrategyStep.UseVisualStyleBackColor = true;
            buttonStrategyStep.Click += button1_Click;
            // 
            // FormCleaningMachine
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(865, 457);
            Controls.Add(buttonStrategyStep);
            Controls.Add(comboBoxStrategy);
            Controls.Add(ButtonCreateCleaningMachine);
            Controls.Add(buttonRight);
            Controls.Add(buttonDown);
            Controls.Add(buttonUp);
            Controls.Add(buttonLeft);
            Controls.Add(buttonCreateMachine);
            Controls.Add(pictureBoxCleaningMachine);
            Margin = new Padding(2);
            Name = "FormCleaningMachine";
            Text = "Очистительная машина";
            ((System.ComponentModel.ISupportInitialize)pictureBoxCleaningMachine).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxCleaningMachine;
        private Button buttonCreateMachine;
        private Button buttonLeft;
        private Button buttonUp;
        private Button buttonDown;
        private Button buttonRight;
        private ComboBox comboBoxStrategy;
        private Button ButtonCreateCleaningMachine;
        private Button buttonStrategyStep;
    }
}