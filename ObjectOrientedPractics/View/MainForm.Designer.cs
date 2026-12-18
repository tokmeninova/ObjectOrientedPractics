namespace ObjectOrientedPractics
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            tabPage1 = new TabPage();
            customersTab1 = new ObjectOrientedPractics.View.Tabs.CustomersTab();
            tabPage2 = new TabPage();
            itemsListBox1 = new ObjectOrientedPractics.View.Tabs.ItemsListBox();
            lab6TabPage = new TabControl();
            tabPage3 = new TabPage();
            cartsTab1 = new ObjectOrientedPractics.View.Tabs.CartsTab();
            tabPage4 = new TabPage();
            ordersTab1 = new ObjectOrientedPractics.View.Tabs.OrdersTab();
            tabPage5 = new TabPage();
            priorityOrdersTab1 = new ObjectOrientedPractics.View.Tabs.PriorityOrdersTab();
            tabPage6 = new TabPage();
            btnTestCompareTo = new Button();
            btnTestEquals = new Button();
            btnTestClone = new Button();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            lab6TabPage.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            tabPage6.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(customersTab1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(192, 67);
            tabPage1.TabIndex = 2;
            tabPage1.Text = "Customers";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // customersTab1
            // 
            customersTab1.BackColor = Color.White;
            customersTab1.Dock = DockStyle.Fill;
            customersTab1.Location = new Point(3, 3);
            customersTab1.Name = "customersTab1";
            customersTab1.Size = new Size(186, 61);
            customersTab1.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(itemsListBox1);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(868, 569);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Items";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // itemsListBox1
            // 
            itemsListBox1.BackColor = Color.White;
            itemsListBox1.Dock = DockStyle.Fill;
            itemsListBox1.Location = new Point(3, 3);
            itemsListBox1.Name = "itemsListBox1";
            itemsListBox1.Size = new Size(862, 563);
            itemsListBox1.TabIndex = 0;
            itemsListBox1.Load += itemsListBox1_Load;
            // 
            // lab6TabPage
            // 
            lab6TabPage.Controls.Add(tabPage2);
            lab6TabPage.Controls.Add(tabPage1);
            lab6TabPage.Controls.Add(tabPage3);
            lab6TabPage.Controls.Add(tabPage4);
            lab6TabPage.Controls.Add(tabPage5);
            lab6TabPage.Controls.Add(tabPage6);
            lab6TabPage.Dock = DockStyle.Fill;
            lab6TabPage.Location = new Point(0, 0);
            lab6TabPage.Name = "lab6TabPage";
            lab6TabPage.SelectedIndex = 0;
            lab6TabPage.Size = new Size(876, 602);
            lab6TabPage.TabIndex = 0;
            lab6TabPage.SelectedIndexChanged += cartsTabPage_SelectedIndexChanged;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(cartsTab1);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(192, 67);
            tabPage3.TabIndex = 3;
            tabPage3.Text = "Carts";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // cartsTab1
            // 
            cartsTab1.BackColor = Color.White;
            cartsTab1.Dock = DockStyle.Fill;
            cartsTab1.Location = new Point(3, 3);
            cartsTab1.Margin = new Padding(0);
            cartsTab1.Name = "cartsTab1";
            cartsTab1.Size = new Size(186, 61);
            cartsTab1.TabIndex = 0;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(ordersTab1);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(192, 67);
            tabPage4.TabIndex = 4;
            tabPage4.Text = "Orders";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // ordersTab1
            // 
            ordersTab1.AutoScroll = true;
            ordersTab1.Dock = DockStyle.Fill;
            ordersTab1.Location = new Point(3, 3);
            ordersTab1.Name = "ordersTab1";
            ordersTab1.Size = new Size(186, 61);
            ordersTab1.TabIndex = 0;
            // 
            // tabPage5
            // 
            tabPage5.AutoScroll = true;
            tabPage5.Controls.Add(priorityOrdersTab1);
            tabPage5.Location = new Point(4, 29);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(192, 67);
            tabPage5.TabIndex = 5;
            tabPage5.Text = "Priority Orders";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // priorityOrdersTab1
            // 
            priorityOrdersTab1.AutoScroll = true;
            priorityOrdersTab1.AutoScrollMinSize = new Size(760, 555);
            priorityOrdersTab1.Dock = DockStyle.Fill;
            priorityOrdersTab1.Location = new Point(3, 3);
            priorityOrdersTab1.Margin = new Padding(3, 4, 3, 4);
            priorityOrdersTab1.MinimumSize = new Size(686, 720);
            priorityOrdersTab1.Name = "priorityOrdersTab1";
            priorityOrdersTab1.Size = new Size(686, 720);
            priorityOrdersTab1.TabIndex = 0;
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(btnTestCompareTo);
            tabPage6.Controls.Add(btnTestEquals);
            tabPage6.Controls.Add(btnTestClone);
            tabPage6.Location = new Point(4, 29);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(3);
            tabPage6.Size = new Size(868, 569);
            tabPage6.TabIndex = 6;
            tabPage6.Text = "Lab 6 Tests";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // btnTestCompareTo
            // 
            btnTestCompareTo.Location = new Point(345, 108);
            btnTestCompareTo.Name = "btnTestCompareTo";
            btnTestCompareTo.Size = new Size(94, 29);
            btnTestCompareTo.TabIndex = 2;
            btnTestCompareTo.Text = "Test CompareTo";
            btnTestCompareTo.UseVisualStyleBackColor = true;
            btnTestCompareTo.Click += btnTestCompareTo_Click;
            // 
            // btnTestEquals
            // 
            btnTestEquals.Location = new Point(202, 108);
            btnTestEquals.Name = "btnTestEquals";
            btnTestEquals.Size = new Size(94, 29);
            btnTestEquals.TabIndex = 1;
            btnTestEquals.Text = "Test Equals";
            btnTestEquals.UseVisualStyleBackColor = true;
            btnTestEquals.Click += btnTestEquals_Click;
            // 
            // btnTestClone
            // 
            btnTestClone.Location = new Point(56, 108);
            btnTestClone.Name = "btnTestClone";
            btnTestClone.Size = new Size(94, 29);
            btnTestClone.TabIndex = 0;
            btnTestClone.Text = "Test Clone";
            btnTestClone.UseVisualStyleBackColor = true;
            btnTestClone.Click += btnTestClone_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(876, 602);
            Controls.Add(lab6TabPage);
            MinimumSize = new Size(720, 490);
            Name = "MainForm";
            Text = "Object Oriented Practices";
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            lab6TabPage.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            tabPage5.ResumeLayout(false);
            tabPage6.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TabPage tabPage1;
        private View.Tabs.CustomersTab customersTab1;
        private TabPage tabPage2;
        private View.Tabs.ItemsListBox itemsListBox1;
        private TabControl lab6TabPage;
        private TabPage tabPage3;
        private View.Tabs.CartsTab cartsTab1;
        private TabPage tabPage4;
        private View.Tabs.OrdersTab ordersTab1;
        private TabPage tabPage5;
        private View.Tabs.PriorityOrdersTab priorityOrdersTab1;
        private TabPage tabPage6;
        private Button btnTestCompareTo;
        private Button btnTestEquals;
        private Button btnTestClone;
    }
}
