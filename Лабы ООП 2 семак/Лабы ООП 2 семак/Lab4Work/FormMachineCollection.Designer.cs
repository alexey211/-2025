namespace Lab4Work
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
            buttonCreateCompany = new Button();
            panelStorage = new Panel();
            buttonCollectionDel = new Button();
            listBoxCollection = new ListBox();
            buttonCollectionAdd = new Button();
            radioButtonList = new RadioButton();
            radioButtonMassive = new RadioButton();
            textBoxCollectionName = new TextBox();
            labelCollectionName = new Label();
            buttonRefresh = new Button();
            buttonGoToCheck = new Button();
            buttonDelMachine = new Button();
            maskedTextBoxPosition = new MaskedTextBox();
            buttonAddCleaningMachine = new Button();
            buttonAddMachine = new Button();
            pictureBox = new PictureBox();
            comboBoxSelectorCompany = new ComboBox();
            groupBoxTools.SuspendLayout();
            panelStorage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTools
            // 
            groupBoxTools.Controls.Add(buttonCreateCompany);
            groupBoxTools.Controls.Add(panelStorage);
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
            // buttonCreateCompany
            // 
            buttonCreateCompany.Location = new Point(9, 298);
            buttonCreateCompany.Name = "buttonCreateCompany";
            buttonCreateCompany.Size = new Size(200, 23);
            buttonCreateCompany.TabIndex = 6;
            buttonCreateCompany.Text = "Создать компанию";
            buttonCreateCompany.UseVisualStyleBackColor = true;
            buttonCreateCompany.Click += buttonCreateCompany_Click;
            // 
            // panelStorage
            // 
            panelStorage.Controls.Add(buttonCollectionDel);
            panelStorage.Controls.Add(listBoxCollection);
            panelStorage.Controls.Add(buttonCollectionAdd);
            panelStorage.Controls.Add(radioButtonList);
            panelStorage.Controls.Add(radioButtonMassive);
            panelStorage.Controls.Add(textBoxCollectionName);
            panelStorage.Controls.Add(labelCollectionName);
            panelStorage.Dock = DockStyle.Top;
            panelStorage.Location = new Point(3, 19);
            panelStorage.Name = "panelStorage";
            panelStorage.Size = new Size(206, 248);
            panelStorage.TabIndex = 7;
            panelStorage.Click += ComboBoxSelectorCompany_SelectedIndexChanged;
            // 
            // buttonCollectionDel
            // 
            buttonCollectionDel.Location = new Point(3, 215);
            buttonCollectionDel.Name = "buttonCollectionDel";
            buttonCollectionDel.Size = new Size(200, 23);
            buttonCollectionDel.TabIndex = 5;
            buttonCollectionDel.Text = "Удалить коллекцию";
            buttonCollectionDel.UseVisualStyleBackColor = true;
            buttonCollectionDel.Click += buttonCollectionDel_Click;
            // 
            // listBoxCollection
            // 
            listBoxCollection.FormattingEnabled = true;
            listBoxCollection.ItemHeight = 15;
            listBoxCollection.Location = new Point(6, 115);
            listBoxCollection.Name = "listBoxCollection";
            listBoxCollection.Size = new Size(194, 94);
            listBoxCollection.TabIndex = 4;
            // 
            // buttonCollectionAdd
            // 
            buttonCollectionAdd.Location = new Point(0, 86);
            buttonCollectionAdd.Name = "buttonCollectionAdd";
            buttonCollectionAdd.Size = new Size(200, 23);
            buttonCollectionAdd.TabIndex = 3;
            buttonCollectionAdd.Text = "Добавить коллекцию";
            buttonCollectionAdd.UseVisualStyleBackColor = true;
            buttonCollectionAdd.Click += buttonCollectionAdd_Click;
            // 
            // radioButtonList
            // 
            radioButtonList.Location = new Point(130, 58);
            radioButtonList.Name = "radioButtonList";
            radioButtonList.Size = new Size(67, 24);
            radioButtonList.TabIndex = 0;
            radioButtonList.Text = "Список";
            // 
            // radioButtonMassive
            // 
            radioButtonMassive.AutoSize = true;
            radioButtonMassive.Location = new Point(16, 61);
            radioButtonMassive.Name = "radioButtonMassive";
            radioButtonMassive.Size = new Size(67, 19);
            radioButtonMassive.TabIndex = 2;
            radioButtonMassive.TabStop = true;
            radioButtonMassive.Text = "Массив";
            radioButtonMassive.UseVisualStyleBackColor = true;
            // 
            // textBoxCollectionName
            // 
            textBoxCollectionName.Location = new Point(6, 32);
            textBoxCollectionName.Name = "textBoxCollectionName";
            textBoxCollectionName.Size = new Size(194, 23);
            textBoxCollectionName.TabIndex = 1;
            // 
            // labelCollectionName
            // 
            labelCollectionName.AutoSize = true;
            labelCollectionName.Location = new Point(44, 14);
            labelCollectionName.Name = "labelCollectionName";
            labelCollectionName.Size = new Size(122, 15);
            labelCollectionName.TabIndex = 0;
            labelCollectionName.Text = "Название коллекции";
            // 
            // buttonRefresh
            // 
            buttonRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonRefresh.Location = new Point(19, 528);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(181, 25);
            buttonRefresh.TabIndex = 6;
            buttonRefresh.Text = "Обновить";
            buttonRefresh.UseVisualStyleBackColor = true;
            buttonRefresh.Click += ButtonRefresh_Click;
            // 
            // buttonGoToCheck
            // 
            buttonGoToCheck.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonGoToCheck.Location = new Point(19, 486);
            buttonGoToCheck.Name = "buttonGoToCheck";
            buttonGoToCheck.Size = new Size(181, 36);
            buttonGoToCheck.TabIndex = 5;
            buttonGoToCheck.Text = "Передать на тесты";
            buttonGoToCheck.UseVisualStyleBackColor = true;
            buttonGoToCheck.Click += ButtonGoToCheck_Click;
            // 
            // buttonDelMachine
            // 
            buttonDelMachine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonDelMachine.Location = new Point(19, 447);
            buttonDelMachine.Name = "buttonDelMachine";
            buttonDelMachine.Size = new Size(181, 33);
            buttonDelMachine.TabIndex = 4;
            buttonDelMachine.Text = "Удалить машину";
            buttonDelMachine.UseVisualStyleBackColor = true;
            buttonDelMachine.Click += ButtonRemoveMachine_Click;
            // 
            // maskedTextBoxPosition
            // 
            maskedTextBoxPosition.Location = new Point(22, 418);
            maskedTextBoxPosition.Mask = "00";
            maskedTextBoxPosition.Name = "maskedTextBoxPosition";
            maskedTextBoxPosition.Size = new Size(181, 23);
            maskedTextBoxPosition.TabIndex = 3;
            maskedTextBoxPosition.ValidatingType = typeof(int);
            // 
            // buttonAddCleaningMachine
            // 
            buttonAddCleaningMachine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonAddCleaningMachine.Location = new Point(19, 371);
            buttonAddCleaningMachine.Name = "buttonAddCleaningMachine";
            buttonAddCleaningMachine.Size = new Size(181, 41);
            buttonAddCleaningMachine.TabIndex = 2;
            buttonAddCleaningMachine.Text = "Добавление уборочной машины";
            buttonAddCleaningMachine.UseVisualStyleBackColor = true;
            buttonAddCleaningMachine.Click += ButtonAddCleaningMachine_Click;
            // 
            // buttonAddMachine
            // 
            buttonAddMachine.Location = new Point(19, 327);
            buttonAddMachine.Name = "buttonAddMachine";
            buttonAddMachine.Size = new Size(181, 38);
            buttonAddMachine.TabIndex = 1;
            buttonAddMachine.Text = "Добавление машины";
            buttonAddMachine.UseVisualStyleBackColor = true;
            buttonAddMachine.Click += ButtonAddMachine_Click;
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
            // comboBoxSelectorCompany
            // 
            comboBoxSelectorCompany.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxSelectorCompany.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSelectorCompany.FormattingEnabled = true;
            comboBoxSelectorCompany.Items.AddRange(new object[] { "Хранилище" });
            comboBoxSelectorCompany.Location = new Point(9, 273);
            comboBoxSelectorCompany.Name = "comboBoxSelectorCompany";
            comboBoxSelectorCompany.Size = new Size(197, 23);
            comboBoxSelectorCompany.TabIndex = 0;
            comboBoxSelectorCompany.SelectedIndexChanged += ComboBoxSelectorCompany_SelectedIndexChanged;
            comboBoxSelectorCompany.Click += ComboBoxSelectorCompany_SelectedIndexChanged;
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
            panelStorage.ResumeLayout(false);
            panelStorage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTools;
        private MaskedTextBox maskedTextBoxPosition;
        private Button buttonAddCleaningMachine;
        private Button buttonAddMachine;
        private ComboBox comboBox1;
        private PictureBox pictureBox;
        private Button buttonDelMachine;
        private Button buttonRefresh;
        private Button buttonGoToCheck;
        private Panel panelStorage;
        private Label labelCollectionName;
        private RadioButton radioButtonMassive;
        private TextBox textBoxCollectionName;
        private RadioButton radioButtonList;
        private Button buttonCollectionDel;
        private ListBox listBoxCollection;
        private Button buttonCollectionAdd;
        private Button buttonCreateCompany;
        private Panel panelCompanyTools;
        private ComboBox comboBoxSelectorCompany;
    }
}