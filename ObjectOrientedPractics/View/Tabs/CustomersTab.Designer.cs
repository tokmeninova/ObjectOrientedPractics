namespace ObjectOrientedPractics.View.Tabs
{
    partial class CustomersTab
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            isPriorityCheckBox = new CheckBox();
            CustomersLabel = new Label();
            button1 = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            button2 = new Button();
            LeftPanel = new Panel();
            customersLeftLayout = new TableLayoutPanel();
            TabTableLayout = new TableLayoutPanel();
            GenerateCustomerButton = new Button();
            LeftButton = new Button();
            RightButton = new Button();
            СustomersListBox = new ListBox();
            CostLabel = new Label();
            IdLabel = new Label();
            IdTextBox = new TextBox();
            SelectedItemTabel = new Label();
            CostTextBox = new TextBox();
            TableLayout = new TableLayoutPanel();
            RightPanel = new Panel();
            addressControl1 = new ObjectOrientedPractics.View.Controls.AddressControl();
            GenerateOrdersButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            LeftPanel.SuspendLayout();
            customersLeftLayout.SuspendLayout();
            TabTableLayout.SuspendLayout();
            TableLayout.SuspendLayout();
            RightPanel.SuspendLayout();
            SuspendLayout();
            // isPriorityCheckBox
            isPriorityCheckBox.AutoSize = true;
            isPriorityCheckBox.Location = new Point(84, 108);
            isPriorityCheckBox.Name = "isPriorityCheckBox";
            isPriorityCheckBox.Size = new Size(100, 24);
            isPriorityCheckBox.Text = "Is Priority";
            isPriorityCheckBox.Enabled = false;
            isPriorityCheckBox.UseVisualStyleBackColor = true;
            // 
            // CustomersLabel
            // 
            CustomersLabel.AutoSize = true;
            CustomersLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            CustomersLabel.Margin = new Padding(0, 11, 0, 0);
            CustomersLabel.Location = new Point(6, 11);
            CustomersLabel.Name = "CustomersLabel";
            CustomersLabel.Size = new Size(84, 20);
            CustomersLabel.TabIndex = 0;
            CustomersLabel.Text = "Сustomers";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = Color.Transparent;
            button1.ForeColor = SystemColors.ControlText;
            button1.Location = new Point(3, 3);
            button1.Name = "button1";
            button1.Size = new Size(141, 50);
            button1.TabIndex = 0;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(button1, 0, 0);
            tableLayoutPanel1.Controls.Add(button2, 1, 0);
            tableLayoutPanel1.Location = new Point(3, 1101);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(443, 56);
            tableLayoutPanel1.TabIndex = 9;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button2.BackColor = Color.Transparent;
            button2.Location = new Point(150, 3);
            button2.Name = "button2";
            button2.Size = new Size(141, 50);
            button2.TabIndex = 1;
            button2.Text = "Remove";
            button2.UseVisualStyleBackColor = false;
            // 
            // LeftPanel
            // 
            LeftPanel.BackColor = Color.White;
            LeftPanel.Controls.Add(customersLeftLayout);
            LeftPanel.Dock = DockStyle.Fill;
            LeftPanel.Location = new Point(3, 3);
            LeftPanel.Name = "LeftPanel";
            LeftPanel.Size = new Size(336, 666);
            LeftPanel.TabIndex = 2;
            LeftPanel.Paint += LeftPanel_Paint;
            // 
            // customersLeftLayout
            // 
            customersLeftLayout.ColumnCount = 1;
            customersLeftLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            customersLeftLayout.Controls.Add(CustomersLabel, 0, 0);
            customersLeftLayout.Controls.Add(СustomersListBox, 0, 1);
            customersLeftLayout.Controls.Add(TabTableLayout, 0, 2);
            customersLeftLayout.Dock = DockStyle.Fill;
            customersLeftLayout.Location = new Point(0, 0);
            customersLeftLayout.Margin = new Padding(0);
            customersLeftLayout.Name = "customersLeftLayout";
            customersLeftLayout.Padding = new Padding(6, 0, 12, 6);
            customersLeftLayout.RowCount = 3;
            customersLeftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            customersLeftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            customersLeftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            customersLeftLayout.Size = new Size(336, 666);
            customersLeftLayout.TabIndex = 0;
            // 
            // TabTableLayout
            // 
            TabTableLayout.Dock = DockStyle.Fill;
            TabTableLayout.Margin = new Padding(0, 4, 0, 0);
            TabTableLayout.ColumnCount = 3;
            TabTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            TabTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            TabTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            TabTableLayout.Controls.Add(GenerateCustomerButton, 2, 0);
            TabTableLayout.Controls.Add(LeftButton, 0, 0);
            TabTableLayout.Controls.Add(RightButton, 1, 0);
            TabTableLayout.Location = new Point(6, 592);
            TabTableLayout.Name = "TabTableLayout";
            TabTableLayout.RowCount = 1;
            TabTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TabTableLayout.Size = new Size(318, 68);
            TabTableLayout.TabIndex = 10;
            // 
            // GenerateCustomerButton
            // 
            GenerateCustomerButton.Dock = DockStyle.Fill;
            GenerateCustomerButton.Location = new Point(215, 3);
            GenerateCustomerButton.Name = "GenerateCustomerButton";
            GenerateCustomerButton.Size = new Size(100, 62);
            GenerateCustomerButton.TabIndex = 3;
            GenerateCustomerButton.Text = "Generate a customer";
            GenerateCustomerButton.UseVisualStyleBackColor = true;
            GenerateCustomerButton.Click += GenerateCustomerButton_Click_1;
            // 
            // LeftButton
            // 
            LeftButton.Dock = DockStyle.Fill;
            LeftButton.BackColor = Color.Transparent;
            LeftButton.ForeColor = SystemColors.ControlText;
            LeftButton.Location = new Point(3, 3);
            LeftButton.Name = "LeftButton";
            LeftButton.Size = new Size(100, 62);
            LeftButton.TabIndex = 0;
            LeftButton.Text = "Add";
            LeftButton.UseVisualStyleBackColor = false;
            // 
            // RightButton
            // 
            RightButton.Dock = DockStyle.Fill;
            RightButton.BackColor = Color.Transparent;
            RightButton.Location = new Point(109, 3);
            RightButton.Name = "RightButton";
            RightButton.Size = new Size(100, 62);
            RightButton.TabIndex = 1;
            RightButton.Text = "Remove";
            RightButton.UseVisualStyleBackColor = false;
            // 
            // СustomersListBox
            // 
            СustomersListBox.Dock = DockStyle.Fill;
            СustomersListBox.Margin = new Padding(0, 3, 0, 3);
            СustomersListBox.FormattingEnabled = true;
            СustomersListBox.IntegralHeight = false;
            СustomersListBox.Location = new Point(6, 37);
            СustomersListBox.Name = "СustomersListBox";
            СustomersListBox.Size = new Size(318, 542);
            СustomersListBox.TabIndex = 1;
            // 
            // CostLabel
            // 
            CostLabel.AutoSize = true;
            CostLabel.Location = new Point(3, 81);
            CostLabel.Name = "CostLabel";
            CostLabel.Size = new Size(79, 20);
            CostLabel.TabIndex = 4;
            CostLabel.Text = "Full Name:";
            // 
            // IdLabel
            // 
            IdLabel.AutoSize = true;
            IdLabel.Location = new Point(3, 48);
            IdLabel.Name = "IdLabel";
            IdLabel.Size = new Size(27, 20);
            IdLabel.TabIndex = 3;
            IdLabel.Text = "ID:";
            // 
            // IdTextBox
            // 
            IdTextBox.BorderStyle = BorderStyle.FixedSingle;
            IdTextBox.Location = new Point(84, 46);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.Size = new Size(186, 27);
            IdTextBox.TabIndex = 1;
            // 
            // SelectedItemTabel
            // 
            SelectedItemTabel.AutoSize = true;
            SelectedItemTabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            SelectedItemTabel.Location = new Point(3, 11);
            SelectedItemTabel.Name = "SelectedItemTabel";
            SelectedItemTabel.Size = new Size(139, 20);
            SelectedItemTabel.TabIndex = 0;
            SelectedItemTabel.Text = "Selected Customer";
            // 
            // CostTextBox
            // 
            CostTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            CostTextBox.BorderStyle = BorderStyle.FixedSingle;
            CostTextBox.Location = new Point(84, 79);
            CostTextBox.MaximumSize = new Size(425, 27);
            CostTextBox.Name = "CostTextBox";
            CostTextBox.Size = new Size(425, 27);
            CostTextBox.TabIndex = 2;
            // 
            // TableLayout
            // 
            TableLayout.BackColor = Color.Transparent;
            TableLayout.ColumnCount = 2;
            TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39.875F));
            TableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60.125F));
            TableLayout.Controls.Add(RightPanel, 1, 0);
            TableLayout.Controls.Add(LeftPanel, 0, 0);
            TableLayout.Dock = DockStyle.Fill;
            TableLayout.Location = new Point(0, 0);
            TableLayout.Name = "TableLayout";
            TableLayout.RowCount = 1;
            TableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TableLayout.Size = new Size(860, 672);
            TableLayout.TabIndex = 1;
            // 
            // RightPanel
            // 
            RightPanel.AutoScroll = true;
            RightPanel.BackColor = Color.White;
            RightPanel.Controls.Add(isPriorityCheckBox);
            RightPanel.Controls.Add(addressControl1);
            RightPanel.Controls.Add(GenerateOrdersButton);
            RightPanel.Controls.Add(CostLabel);
            RightPanel.Controls.Add(IdLabel);
            RightPanel.Controls.Add(CostTextBox);
            RightPanel.Controls.Add(IdTextBox);
            RightPanel.Controls.Add(SelectedItemTabel);
            RightPanel.Dock = DockStyle.Fill;
            RightPanel.Location = new Point(345, 3);
            RightPanel.Name = "RightPanel";
            RightPanel.Size = new Size(512, 666);
            RightPanel.TabIndex = 1;
            // 
            // addressControl1
            // 
            addressControl1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            addressControl1.Location = new Point(3, 135);
            addressControl1.MaximumSize = new Size(506, 0);
            addressControl1.MinimumSize = new Size(0, 183);
            addressControl1.Name = "addressControl1";
            addressControl1.Size = new Size(506, 210);
            addressControl1.TabIndex = 5;
            // 
            // GenerateOrdersButton
            // 
            GenerateOrdersButton.Location = new Point(3, 360);
            GenerateOrdersButton.Name = "GenerateOrdersButton";
            GenerateOrdersButton.Size = new Size(139, 40);
            GenerateOrdersButton.TabIndex = 6;
            GenerateOrdersButton.Text = "Generate orders";
            GenerateOrdersButton.UseVisualStyleBackColor = true;
            // 
            // CustomersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(TableLayout);
            Name = "CustomersTab";
            Size = new Size(860, 672);
            tableLayoutPanel1.ResumeLayout(false);
            LeftPanel.ResumeLayout(false);
            customersLeftLayout.ResumeLayout(false);
            customersLeftLayout.PerformLayout();
            TabTableLayout.ResumeLayout(false);
            TableLayout.ResumeLayout(false);
            RightPanel.ResumeLayout(false);
            RightPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label CustomersLabel;
        private Button button1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button button2;
        private Panel LeftPanel;
        private TableLayoutPanel customersLeftLayout;
        private ListBox СustomersListBox;
        private Label CostLabel;
        private Label IdLabel;
        private TextBox IdTextBox;
        private Label SelectedItemTabel;
        private TextBox CostTextBox;
        private TableLayoutPanel TableLayout;
        private Panel RightPanel;
        private TableLayoutPanel TabTableLayout;
        private Button LeftButton;
        private Button RightButton;
        private Button GenerateCustomerButton;
        private Controls.AddressControl addressControl1;
        private Button GenerateOrdersButton;
        private CheckBox isPriorityCheckBox;
    }
}
