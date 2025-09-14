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
            buttonCreate = new Button();
            buttonLeft = new Button();
            buttonUp = new Button();
            buttonDown = new Button();
            buttonRight = new Button();
            buttonCreateTruck = new Button();
            comboBoxStrategy = new ComboBox();
            buttonStrategyStep = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCleaningMachine).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxCleaningMachine
            // 
            pictureBoxCleaningMachine.Dock = DockStyle.Fill;
            pictureBoxCleaningMachine.Location = new Point(0, 0);
            pictureBoxCleaningMachine.Margin = new Padding(2, 2, 2, 2);
            pictureBoxCleaningMachine.Name = "pictureBoxCleaningMachine";
            pictureBoxCleaningMachine.Size = new Size(986, 457);
            pictureBoxCleaningMachine.TabIndex = 0;
            pictureBoxCleaningMachine.TabStop = false;
            // 
            // buttonCreate
            // 
            buttonCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreate.Location = new Point(8, 418);
            buttonCreate.Margin = new Padding(2, 2, 2, 2);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(248, 29);
            buttonCreate.TabIndex = 1;
            buttonCreate.Text = "Создать уборочную машину";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += ButtonCreateCleaningMachine_Click;
            // 
            // buttonLeft
            // 
            buttonLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonLeft.BackgroundImage = Properties.Resources.arrowLeft;
            buttonLeft.BackgroundImageLayout = ImageLayout.Stretch;
            buttonLeft.Location = new Point(862, 418);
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
            buttonUp.Location = new Point(901, 384);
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
            buttonDown.Location = new Point(901, 418);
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
            buttonRight.Location = new Point(992, 418);
            buttonRight.Margin = new Padding(2, 2, 2, 2);
            buttonRight.Name = "buttonRight";
            buttonRight.Size = new Size(35, 30);
            buttonRight.TabIndex = 5;
            buttonRight.UseVisualStyleBackColor = true;
            buttonRight.Click += ButtonMove_Click;
            // 
            // buttonCreateTruck
            // 
            buttonCreateTruck.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreateTruck.Location = new Point(275, 417);
            buttonCreateTruck.Margin = new Padding(2, 2, 2, 2);
            buttonCreateTruck.Name = "buttonCreateTruck";
            buttonCreateTruck.Size = new Size(248, 30);
            buttonCreateTruck.TabIndex = 6;
            buttonCreateTruck.Text = "Создать машину";
            buttonCreateTruck.UseVisualStyleBackColor = true;
            buttonCreateTruck.Click += buttonCreateMachine_Click;
            // 
            // comboBoxStrategy
            // 
            comboBoxStrategy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBoxStrategy.FormattingEnabled = true;
            comboBoxStrategy.Items.AddRange(new object[] { "К центру ", "К краю" });
            comboBoxStrategy.Location = new Point(845, 10);
            comboBoxStrategy.Margin = new Padding(1, 1, 1, 1);
            comboBoxStrategy.Name = "comboBoxStrategy";
            comboBoxStrategy.Size = new Size(131, 23);
            comboBoxStrategy.TabIndex = 7;
            // 
            // buttonStrategyStep
            // 
            buttonStrategyStep.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonStrategyStep.Location = new Point(846, 45);
            buttonStrategyStep.Margin = new Padding(2, 2, 2, 2);
            buttonStrategyStep.Name = "buttonStrategyStep";
            buttonStrategyStep.Size = new Size(130, 22);
            buttonStrategyStep.TabIndex = 8;
            buttonStrategyStep.Text = "Шаг";
            buttonStrategyStep.UseVisualStyleBackColor = true;
            buttonStrategyStep.Click += button1_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.BackgroundImage = Properties.Resources.arrowRight;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Location = new Point(940, 418);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(35, 30);
            button1.TabIndex = 9;
            button1.UseVisualStyleBackColor = true;
            button1.Click += ButtonMove_Click;
            // 
            // FormCleaningMachine
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(986, 457);
            Controls.Add(button1);
            Controls.Add(buttonStrategyStep);
            Controls.Add(comboBoxStrategy);
            Controls.Add(buttonCreateTruck);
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
        private ComboBox comboBoxStrategy;
        private Button buttonCreateTruck;
        private Button buttonStrategyStep;
        private Button button1;
    }
}