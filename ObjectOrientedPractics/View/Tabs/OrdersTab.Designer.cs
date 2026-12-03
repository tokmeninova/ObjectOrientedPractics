using System.Drawing;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    partial class OrdersTab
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
        /// Требуемый метод для поддержки конструктора.
        /// </summary>
        private void InitializeComponent()
        {

            showOnlyPriorityOrdersCheckBox = new CheckBox();
            priorityColumn = new DataGridViewTextBoxColumn();
            mainTableLayoutPanel = new TableLayoutPanel();
            leftPanel = new Panel();
            leftTableLayoutPanel = new TableLayoutPanel();
            findPanel = new TableLayoutPanel();
            findLabel = new Label();
            findTextBox = new TextBox();
            ordersLabel = new Label();
            ordersDataGridView = new DataGridView();
            rightPanel = new Panel();
            orderControl1 = new ObjectOrientedPractics.View.OrderControl();
            idColumn = new DataGridViewTextBoxColumn();
            createdColumn = new DataGridViewTextBoxColumn();
            customerColumn = new DataGridViewTextBoxColumn();
            addressColumn = new DataGridViewTextBoxColumn();
            amountColumn = new DataGridViewTextBoxColumn();
            statusColumn = new DataGridViewTextBoxColumn();
            mainTableLayoutPanel.SuspendLayout();
            leftPanel.SuspendLayout();
            leftTableLayoutPanel.SuspendLayout();
            findPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ordersDataGridView).BeginInit();
            rightPanel.SuspendLayout();
            SuspendLayout();

            
            // 
            // mainTableLayoutPanel
            // 
            mainTableLayoutPanel.ColumnCount = 2;
            mainTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47F));
            mainTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53F));
            mainTableLayoutPanel.Controls.Add(leftPanel, 0, 0);
            mainTableLayoutPanel.Controls.Add(rightPanel, 1, 0);
            mainTableLayoutPanel.Dock = DockStyle.Fill;
            mainTableLayoutPanel.Location = new Point(0, 0);
            mainTableLayoutPanel.Margin = new Padding(0);
            mainTableLayoutPanel.MinimumSize = new Size(780, 510);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.Padding = new Padding(10);
            mainTableLayoutPanel.RowCount = 1;
            mainTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTableLayoutPanel.Size = new Size(940, 620);
            mainTableLayoutPanel.TabIndex = 0;
            // 
            // leftPanel
            // 
            leftPanel.Controls.Add(leftTableLayoutPanel);
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Location = new Point(10, 10);
            leftPanel.Margin = new Padding(0, 0, 8, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(424, 600);
            leftPanel.TabIndex = 0;
            // 
            // leftTableLayoutPanel
            // 
            leftTableLayoutPanel.ColumnCount = 1;
            leftTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            leftTableLayoutPanel.Controls.Add(ordersLabel, 0, 0);
            leftTableLayoutPanel.Controls.Add(showOnlyPriorityOrdersCheckBox, 0, 1);
            leftTableLayoutPanel.Controls.Add(ordersDataGridView, 0, 2);
            leftTableLayoutPanel.Controls.Add( findPanel, 0, 3);
            leftTableLayoutPanel.Dock = DockStyle.Fill;
            leftTableLayoutPanel.Location = new Point(0, 0);
            leftTableLayoutPanel.Name = "leftTableLayoutPanel";
            leftTableLayoutPanel.RowCount = 4;

            leftTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            leftTableLayoutPanel.RowStyles.Add( new RowStyle(SizeType.Absolute, 32F));
            leftTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            leftTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            leftTableLayoutPanel.Size = new Size(424, 600);
            leftTableLayoutPanel.TabIndex = 0;
            // 
            // findPanel
            // 
            findPanel.ColumnCount = 2;
            findPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 55F));
            findPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            findPanel.Controls.Add(findLabel, 0, 0);
            findPanel.Controls.Add(findTextBox, 1, 0);
            findPanel.Dock = DockStyle.Fill;
            findPanel.Margin = new Padding(0, 5, 3, 0);
            findPanel.Name = "findPanel";
            findPanel.RowCount = 1;
            findPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            findPanel.TabIndex = 1;
            // 
            // findLabel
            // 
            findLabel.AutoSize = true;
            findLabel.Dock = DockStyle.Fill;
            findLabel.Name = "findLabel";
            findLabel.Text = "Find:";
            findLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // findTextBox
            // 
            findTextBox.Dock = DockStyle.Top;
            findTextBox.Margin = new Padding(0, 3, 0, 3);
            findTextBox.Name = "findTextBox";
            findTextBox.TabIndex = 0;
            // 
            // ordersLabel
            // 
            ordersLabel.AutoSize = true;
            ordersLabel.Dock = DockStyle.Fill;
            ordersLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ordersLabel.Location = new Point(3, 0);
            ordersLabel.Name = "ordersLabel";
            ordersLabel.Size = new Size(418, 32);
            ordersLabel.TabIndex = 0;
            ordersLabel.Text = "Orders";
            ordersLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // showOnlyPriorityOrdersCheckBox
            //
            showOnlyPriorityOrdersCheckBox.AutoSize = true;
            showOnlyPriorityOrdersCheckBox.Dock = DockStyle.Fill;
            showOnlyPriorityOrdersCheckBox.Margin = new Padding(3);
            showOnlyPriorityOrdersCheckBox.Name =
                "showOnlyPriorityOrdersCheckBox";
            showOnlyPriorityOrdersCheckBox.Text =
                "Show Only Priority Orders";
            showOnlyPriorityOrdersCheckBox.Checked = false;
            showOnlyPriorityOrdersCheckBox.UseVisualStyleBackColor = true;
            // 
            // ordersDataGridView
            // 
            ordersDataGridView.AllowUserToAddRows = false;
            ordersDataGridView.AllowUserToDeleteRows = false;
            ordersDataGridView.AllowUserToResizeRows = false;
            ordersDataGridView.AllowUserToOrderColumns = false;
            ordersDataGridView.AllowUserToResizeColumns = false;
            ordersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ordersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ordersDataGridView.Columns.AddRange(new DataGridViewColumn[]{priorityColumn,idColumn,createdColumn,customerColumn,addressColumn,amountColumn,statusColumn});
            ordersDataGridView.Dock = DockStyle.Fill;
            ordersDataGridView.Location = new Point(0, 32);
            ordersDataGridView.Margin = new Padding(0, 0, 3, 0);
            ordersDataGridView.MultiSelect = false;
            ordersDataGridView.Name = "ordersDataGridView";
            ordersDataGridView.ReadOnly = true;
            idColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            createdColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            customerColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            addressColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            amountColumn.SortMode =DataGridViewColumnSortMode.Programmatic;
            statusColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            ordersDataGridView.RowHeadersVisible = false;
            ordersDataGridView.RowHeadersWidth = 51;
            ordersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ordersDataGridView.Size = new Size(421, 568);
            ordersDataGridView.TabIndex = 0;
            ordersDataGridView.CellContentClick += ordersDataGridView_CellContentClick;
            // 
            // rightPanel
            // 
            rightPanel.AutoScroll = true;
            rightPanel.Controls.Add(orderControl1);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(450, 10);
            rightPanel.Margin = new Padding(8, 0, 0, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(480, 600);
            rightPanel.TabIndex = 1;
            // 
            // orderControl1
            //
            orderControl1.Dock = DockStyle.Fill;
            orderControl1.Location = new Point(0, 0);
            orderControl1.Margin = new Padding(0);
            orderControl1.Name = "orderControl1";
            orderControl1.Size = new Size(480, 600);
            orderControl1.TabIndex = 0;
            //
            // priorityColumn
            //
            priorityColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;
            priorityColumn.HeaderText = "";
            priorityColumn.MinimumWidth = 30;
            priorityColumn.Name = "priorityColumn";
            priorityColumn.ReadOnly = true;
            priorityColumn.Resizable = DataGridViewTriState.False;
            priorityColumn.SortMode =
                DataGridViewColumnSortMode.NotSortable;
            priorityColumn.Width = 30;
            priorityColumn.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            priorityColumn.DefaultCellStyle.ForeColor =
                Color.DarkGoldenrod;
            //
            // idColumn
            // 
            idColumn.FillWeight = 14F;
            idColumn.HeaderText = "Id";
            idColumn.MinimumWidth = 38;
            idColumn.Name = "idColumn";
            idColumn.ReadOnly = true;
            // 
            // createdColumn
            // 
            createdColumn.FillWeight = 25F;
            createdColumn.HeaderText = "Created";
            createdColumn.MinimumWidth = 70;
            createdColumn.Name = "createdColumn";
            createdColumn.ReadOnly = true;
            // 
            // customerColumn
            // 
            customerColumn.FillWeight = 35F;
            customerColumn.HeaderText = "Customer Full Name";
            customerColumn.MinimumWidth = 90;
            customerColumn.Name = "customerColumn";
            customerColumn.ReadOnly = true;
            // 
            // addressColumn
            // 
            addressColumn.HeaderText = "Delivery Address";
            addressColumn.MinimumWidth = 6;
            addressColumn.Name = "addressColumn";
            addressColumn.ReadOnly = true;
            addressColumn.Visible = false;
            //
            // amountColumn
            //
            amountColumn.FillWeight = 25F;
            amountColumn.HeaderText = "Amount";
            amountColumn.MinimumWidth = 65;
            amountColumn.Name = "amountColumn";
            amountColumn.ReadOnly = true;
            amountColumn.Visible = true;
            // 
            // statusColumn
            // 
            statusColumn.FillWeight = 26F;
            statusColumn.HeaderText = "Order Status";
            statusColumn.MinimumWidth = 84;
            statusColumn.Name = "statusColumn";
            statusColumn.ReadOnly = true;
            // 
            // OrdersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(mainTableLayoutPanel);
            Name = "OrdersTab";
            Size = new Size(940, 620);
            Load += OrdersTab_Load;
            mainTableLayoutPanel.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            findPanel.ResumeLayout(false);
            findPanel.PerformLayout();
            leftTableLayoutPanel.ResumeLayout(false);
            leftTableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ordersDataGridView).EndInit();
            rightPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainTableLayoutPanel;
        private Panel leftPanel;
        private TableLayoutPanel leftTableLayoutPanel;
        private TableLayoutPanel findPanel;
        private Label findLabel;
        private TextBox findTextBox;
        private DataGridView ordersDataGridView;
        private Label ordersLabel;
        private Panel rightPanel;
        private ObjectOrientedPractics.View.OrderControl orderControl1;
        private DataGridViewTextBoxColumn idColumn;
        private DataGridViewTextBoxColumn createdColumn;
        private DataGridViewTextBoxColumn customerColumn;
        private DataGridViewTextBoxColumn addressColumn;
        private DataGridViewTextBoxColumn amountColumn;
        private DataGridViewTextBoxColumn statusColumn;
        private CheckBox showOnlyPriorityOrdersCheckBox;
        private DataGridViewTextBoxColumn priorityColumn;

    }
}