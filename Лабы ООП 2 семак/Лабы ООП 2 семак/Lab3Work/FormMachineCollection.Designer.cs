namespace Lab3Work
{
    partial class FormMachineCollection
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
            groupBoxTools = new GroupBox();
            buttonRefresh = new Button();
            buttonGoToCheck = new Button();
            buttonDelMachine = new Button();
            maskedTextBoxPosition = new MaskedTextBox();
            buttonAddCleaningMachine = new Button();
            buttonAddMachine = new Button();
            comboBoxSelectorCompany = new ComboBox();
            pictureBox = new PictureBox();
            groupBoxTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTools
            // 
            groupBoxTools.Controls.Add(buttonRefresh);
            groupBoxTools.Controls.Add(buttonGoToCheck);
            groupBoxTools.Controls.Add(buttonDelMachine);
            groupBoxTools.Controls.Add(maskedTextBoxPosition);
            groupBoxTools.Controls.Add(buttonAddCleaningMachine);
            groupBoxTools.Controls.Add(buttonAddMachine);
            groupBoxTools.Controls.Add(comboBoxSelectorCompany);
            groupBoxTools.Dock = DockStyle.Right;
            groupBoxTools.Location = new Point(710, 0);
            groupBoxTools.Name = "groupBoxTools";
            groupBoxTools.Size = new Size(212, 559);
            groupBoxTools.TabIndex = 0;
            groupBoxTools.TabStop = false;
            groupBoxTools.Text = "Инструменты";
            // 
            // buttonRefresh
            // 
            buttonRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonRefresh.Location = new Point(19, 477);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(181, 41);
            buttonRefresh.TabIndex = 6;
            buttonRefresh.Text = "Обновить";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += ButtonRefresh_Click;
            // 
            // buttonGoToCheck
            // 
            buttonGoToCheck.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonGoToCheck.Location = new Point(19, 382);
            buttonGoToCheck.Name = "buttonGoToCheck";
            buttonGoToCheck.Size = new Size(181, 41);
            buttonGoToCheck.TabIndex = 5;
            buttonGoToCheck.Text = "Передать на тесты";
            buttonGoToCheck.UseVisualStyleBackColor = true;
            buttonGoToCheck.Click += ButtonGoToCheck_Click;
            // 
            // buttonDelMachine
            // 
            buttonDelMachine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonDelMachine.Location = new Point(19, 235);
            buttonDelMachine.Name = "buttonDelMachine";
            buttonDelMachine.Size = new Size(181, 41);
            buttonDelMachine.TabIndex = 4;
            buttonDelMachine.Text = "Удалить машину";
            buttonDelMachine.UseVisualStyleBackColor = true;
            buttonDelMachine.Click += ButtonRemoveMachine_Click;
            // 
            // maskedTextBoxPosition
            // 
            maskedTextBoxPosition.Location = new Point(19, 206);
            maskedTextBoxPosition.Mask = "00";
            maskedTextBoxPosition.Name = "maskedTextBoxPosition";
            maskedTextBoxPosition.Size = new Size(181, 23);
            maskedTextBoxPosition.TabIndex = 3;
            maskedTextBoxPosition.ValidatingType = typeof(int);
            // 
            // buttonAddCleaningMachine
            // 
            buttonAddCleaningMachine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonAddCleaningMachine.Location = new Point(19, 139);
            buttonAddCleaningMachine.Name = "buttonAddCleaningMachine";
            buttonAddCleaningMachine.Size = new Size(181, 41);
            buttonAddCleaningMachine.TabIndex = 2;
            buttonAddCleaningMachine.Text = "Добавление уборочной машины";
            buttonAddCleaningMachine.UseVisualStyleBackColor = true;
            buttonAddCleaningMachine.Click += ButtonAddCleaningMachine_Click;
            // 
            // buttonAddMachine
            // 
            buttonAddMachine.Location = new Point(19, 73);
            buttonAddMachine.Name = "buttonAddMachine";
            buttonAddMachine.Size = new Size(181, 38);
            buttonAddMachine.TabIndex = 1;
            buttonAddMachine.Text = "Добавление машины";
            buttonAddMachine.UseVisualStyleBackColor = true;
            buttonAddMachine.Click += ButtonAddMachine_Click;
            // 
            // comboBoxSelectorCompany
            // 
            comboBoxSelectorCompany.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxSelectorCompany.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSelectorCompany.FormattingEnabled = true;
            comboBoxSelectorCompany.Items.AddRange(new object[] { "Хранилище" });
            comboBoxSelectorCompany.Location = new Point(19, 22);
            comboBoxSelectorCompany.Name = "comboBoxSelectorCompany";
            comboBoxSelectorCompany.Size = new Size(181, 23);
            comboBoxSelectorCompany.TabIndex = 0;
            comboBoxSelectorCompany.SelectedIndexChanged += ComboBoxSelectorCompany_SelectedIndexChanged;
            comboBoxSelectorCompany.Click += ComboBoxSelectorCompany_SelectedIndexChanged;
            // 
            // pictureBox
            // 
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.Location = new Point(0, 0);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(710, 559);
            pictureBox.TabIndex = 1;
            pictureBox.TabStop = false;
            // 
            // FormMachineCollection
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(922, 559);
            Controls.Add(pictureBox);
            Controls.Add(groupBoxTools);
            Name = "FormMachineCollection";
            Text = "Коллекция машин";
            groupBoxTools.ResumeLayout(false);
            groupBoxTools.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTools;
        private ComboBox comboBoxSelectorCompany;
        private MaskedTextBox maskedTextBoxPosition;
        private Button buttonAddCleaningMachine;
        private Button buttonAddMachine;
        private PictureBox pictureBox;
        private Button buttonDelMachine;
        private Button buttonRefresh;
        private Button buttonGoToCheck;
    }
}