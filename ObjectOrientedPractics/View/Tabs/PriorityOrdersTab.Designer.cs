using System.Drawing;
using System.Windows.Forms;
using ObjectOrientedPractics.View.Controls;

namespace ObjectOrientedPractics.View.Tabs
{
    partial class PriorityOrdersTab
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            selectedOrderLabel = new Label();
            idLabel = new Label();
            idTextBox = new TextBox();
            createdLabel = new Label();
            createdTextBox = new TextBox();
            statusLabel = new Label();
            statusComboBox = new ComboBox();
            priorityOptionsLabel = new Label();
            deliveryDateLabel = new Label();
            deliveryDateTimePicker = new DateTimePicker();
            deliveryTimeLabel = new Label();
            deliveryTimeComboBox = new ComboBox();
            deliveryAddressControl = new AddressControl();
            orderItemsListBox = new ListBox();
            amountLabel = new Label();
            amountValueLabel = new Label();
            addItemButton = new Button();
            removeItemButton = new Button();
            clearOrderButton = new Button();
            scrollingViewport = new Panel();
            rootLayout = new TableLayoutPanel();
            topGrid = new TableLayoutPanel();
            orderDetails = new TableLayoutPanel();
            priorityDetails = new TableLayoutPanel();
            itemsPanel = new TableLayoutPanel();
            orderItemsGroupBox = new Panel();
            label1 = new Label();
            footerPanel = new TableLayoutPanel();
            buttonsPanel = new FlowLayoutPanel();
            scrollingViewport.SuspendLayout();
            rootLayout.SuspendLayout();
            topGrid.SuspendLayout();
            orderDetails.SuspendLayout();
            priorityDetails.SuspendLayout();
            itemsPanel.SuspendLayout();
            orderItemsGroupBox.SuspendLayout();
            footerPanel.SuspendLayout();
            buttonsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // selectedOrderLabel
            // 
            selectedOrderLabel.Anchor = AnchorStyles.Left;
            selectedOrderLabel.AutoSize = true;
            orderDetails.SetColumnSpan(selectedOrderLabel, 2);
            selectedOrderLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            selectedOrderLabel.Location = new Point(3, 8);
            selectedOrderLabel.Name = "selectedOrderLabel";
            selectedOrderLabel.Size = new Size(111, 20);
            selectedOrderLabel.TabIndex = 0;
            selectedOrderLabel.Text = "Selected Order";
            // 
            // idLabel
            // 
            idLabel.Anchor = AnchorStyles.Left;
            idLabel.AutoSize = true;
            idLabel.Location = new Point(3, 45);
            idLabel.Name = "idLabel";
            idLabel.Size = new Size(27, 20);
            idLabel.TabIndex = 1;
            idLabel.Text = "ID:";
            // 
            // idTextBox
            // 
            idTextBox.Dock = DockStyle.Fill;
            idTextBox.Location = new Point(106, 40);
            idTextBox.Margin = new Padding(3, 4, 3, 4);
            idTextBox.Name = "idTextBox";
            idTextBox.ReadOnly = true;
            idTextBox.Size = new Size(297, 27);
            idTextBox.TabIndex = 0;
            // 
            // createdLabel
            // 
            createdLabel.Anchor = AnchorStyles.Left;
            createdLabel.AutoSize = true;
            createdLabel.Location = new Point(3, 84);
            createdLabel.Name = "createdLabel";
            createdLabel.Size = new Size(64, 20);
            createdLabel.TabIndex = 2;
            createdLabel.Text = "Created:";
            // 
            // createdTextBox
            // 
            createdTextBox.Dock = DockStyle.Fill;
            createdTextBox.Location = new Point(106, 79);
            createdTextBox.Margin = new Padding(3, 4, 3, 4);
            createdTextBox.Name = "createdTextBox";
            createdTextBox.ReadOnly = true;
            createdTextBox.Size = new Size(297, 27);
            createdTextBox.TabIndex = 1;
            // 
            // statusLabel
            // 
            statusLabel.Anchor = AnchorStyles.Left;
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(3, 124);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(52, 20);
            statusLabel.TabIndex = 3;
            statusLabel.Text = "Status:";
            // 
            // statusComboBox
            // 
            statusComboBox.Dock = DockStyle.Fill;
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.Location = new Point(106, 118);
            statusComboBox.Margin = new Padding(3, 4, 3, 4);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.Size = new Size(297, 28);
            statusComboBox.TabIndex = 2;
            // 
            // priorityOptionsLabel
            // 
            priorityOptionsLabel.Anchor = AnchorStyles.Left;
            priorityOptionsLabel.AutoSize = true;
            priorityDetails.SetColumnSpan(priorityOptionsLabel, 2);
            priorityOptionsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            priorityOptionsLabel.Location = new Point(3, 8);
            priorityOptionsLabel.Name = "priorityOptionsLabel";
            priorityOptionsLabel.Size = new Size(120, 20);
            priorityOptionsLabel.TabIndex = 0;
            priorityOptionsLabel.Text = "Priority Options";
            // 
            // deliveryDateLabel
            // 
            deliveryDateLabel.Anchor = AnchorStyles.Left;
            deliveryDateLabel.AutoSize = true;
            deliveryDateLabel.Location = new Point(3, 45);
            deliveryDateLabel.Name = "deliveryDateLabel";
            deliveryDateLabel.Size = new Size(102, 20);
            deliveryDateLabel.TabIndex = 1;
            deliveryDateLabel.Text = "Delivery Date:";
            // 
            // deliveryDateTimePicker
            // 
            deliveryDateTimePicker.Dock = DockStyle.Fill;
            deliveryDateTimePicker.Format = DateTimePickerFormat.Short;
            deliveryDateTimePicker.Location = new Point(123, 40);
            deliveryDateTimePicker.Margin = new Padding(3, 4, 3, 4);
            deliveryDateTimePicker.Name = "deliveryDateTimePicker";
            deliveryDateTimePicker.Size = new Size(295, 27);
            deliveryDateTimePicker.TabIndex = 3;
            // 
            // deliveryTimeLabel
            // 
            deliveryTimeLabel.Anchor = AnchorStyles.Left;
            deliveryTimeLabel.AutoSize = true;
            deliveryTimeLabel.Location = new Point(3, 84);
            deliveryTimeLabel.Name = "deliveryTimeLabel";
            deliveryTimeLabel.Size = new Size(103, 20);
            deliveryTimeLabel.TabIndex = 4;
            deliveryTimeLabel.Text = "Delivery Time:";
            // 
            // deliveryTimeComboBox
            // 
            deliveryTimeComboBox.Dock = DockStyle.Fill;
            deliveryTimeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            deliveryTimeComboBox.Location = new Point(123, 79);
            deliveryTimeComboBox.Margin = new Padding(3, 4, 3, 4);
            deliveryTimeComboBox.Name = "deliveryTimeComboBox";
            deliveryTimeComboBox.Size = new Size(295, 28);
            deliveryTimeComboBox.TabIndex = 4;
            // 
            // deliveryAddressControl
            // 
            deliveryAddressControl.Dock = DockStyle.Fill;
            deliveryAddressControl.Location = new Point(17, 166);
            deliveryAddressControl.Margin = new Padding(3, 0, 3, 0);
            deliveryAddressControl.MaximumSize = new Size(820, 0);
            deliveryAddressControl.MinimumSize = new Size(0, 183);
            deliveryAddressControl.Name = "deliveryAddressControl";
            deliveryAddressControl.Size = new Size(820, 213);
            deliveryAddressControl.TabIndex = 5;
            // 
            // orderItemsListBox
            // 
            orderItemsListBox.Dock = DockStyle.Fill;
            orderItemsListBox.Font = new Font("Segoe UI", 9F);
            orderItemsListBox.IntegralHeight = false;
            orderItemsListBox.Location = new Point(9, 0);
            orderItemsListBox.Margin = new Padding(0);
            orderItemsListBox.Name = "orderItemsListBox";
            orderItemsListBox.Size = new Size(817, 192);
            orderItemsListBox.TabIndex = 6;
            // 
            // amountLabel
            // 
            amountLabel.Dock = DockStyle.Fill;
            amountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            amountLabel.Location = new Point(549, 0);
            amountLabel.Name = "amountLabel";
            amountLabel.Size = new Size(289, 31);
            amountLabel.TabIndex = 1;
            amountLabel.Text = "Amount:";
            amountLabel.TextAlign = ContentAlignment.BottomRight;
            // 
            // amountValueLabel
            // 
            amountValueLabel.Dock = DockStyle.Fill;
            amountValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            amountValueLabel.Location = new Point(549, 31);
            amountValueLabel.Name = "amountValueLabel";
            amountValueLabel.Size = new Size(289, 58);
            amountValueLabel.TabIndex = 2;
            amountValueLabel.Text = "0,00";
            amountValueLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // addItemButton
            // 
            addItemButton.Location = new Point(3, 4);
            addItemButton.Margin = new Padding(3, 4, 3, 4);
            addItemButton.Name = "addItemButton";
            addItemButton.Size = new Size(120, 40);
            addItemButton.TabIndex = 7;
            addItemButton.Text = "Add Item";
            addItemButton.UseVisualStyleBackColor = true;
            // 
            // removeItemButton
            // 
            removeItemButton.Enabled = false;
            removeItemButton.Location = new Point(129, 4);
            removeItemButton.Margin = new Padding(3, 4, 3, 4);
            removeItemButton.Name = "removeItemButton";
            removeItemButton.Size = new Size(126, 40);
            removeItemButton.TabIndex = 8;
            removeItemButton.Text = "Remove Item";
            removeItemButton.UseVisualStyleBackColor = true;
            // 
            // clearOrderButton
            // 
            clearOrderButton.Location = new Point(261, 4);
            clearOrderButton.Margin = new Padding(3, 4, 3, 4);
            clearOrderButton.Name = "clearOrderButton";
            clearOrderButton.Size = new Size(126, 40);
            clearOrderButton.TabIndex = 9;
            clearOrderButton.Text = "Clear Order";
            clearOrderButton.UseVisualStyleBackColor = true;
            // 
            // scrollingViewport
            // 
            scrollingViewport.AutoScroll = true;
            scrollingViewport.Controls.Add(rootLayout);
            scrollingViewport.Dock = DockStyle.Fill;
            scrollingViewport.Location = new Point(0, 0);
            scrollingViewport.Margin = new Padding(3, 4, 3, 4);
            scrollingViewport.Name = "scrollingViewport";
            scrollingViewport.Size = new Size(869, 733);
            scrollingViewport.TabIndex = 0;
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(topGrid, 0, 0);
            rootLayout.Controls.Add(deliveryAddressControl, 0, 1);
            rootLayout.Controls.Add(itemsPanel, 0, 2);
            rootLayout.Controls.Add(footerPanel, 0, 3);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(0, 0);
            rootLayout.Margin = new Padding(0);
            rootLayout.MinimumSize = new Size(651, 653);
            rootLayout.Name = "rootLayout";
            rootLayout.Padding = new Padding(14, 11, 14, 11);
            rootLayout.RowCount = 4;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 155F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 213F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 89F));
            rootLayout.Size = new Size(869, 733);
            rootLayout.TabIndex = 0;
            // 
            // topGrid
            // 
            topGrid.ColumnCount = 2;
            topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            topGrid.Controls.Add(orderDetails, 0, 0);
            topGrid.Controls.Add(priorityDetails, 1, 0);
            topGrid.Dock = DockStyle.Fill;
            topGrid.Location = new Point(14, 11);
            topGrid.Margin = new Padding(0);
            topGrid.Name = "topGrid";
            topGrid.RowCount = 1;
            topGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            topGrid.Size = new Size(841, 155);
            topGrid.TabIndex = 0;
            // 
            // orderDetails
            // 
            orderDetails.ColumnCount = 2;
            orderDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 103F));
            orderDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            orderDetails.Controls.Add(selectedOrderLabel, 0, 0);
            orderDetails.Controls.Add(idLabel, 0, 1);
            orderDetails.Controls.Add(idTextBox, 1, 1);
            orderDetails.Controls.Add(createdLabel, 0, 2);
            orderDetails.Controls.Add(createdTextBox, 1, 2);
            orderDetails.Controls.Add(statusLabel, 0, 3);
            orderDetails.Controls.Add(statusComboBox, 1, 3);
            orderDetails.Dock = DockStyle.Fill;
            orderDetails.Location = new Point(0, 0);
            orderDetails.Margin = new Padding(0, 0, 14, 0);
            orderDetails.Name = "orderDetails";
            orderDetails.RowCount = 4;
            orderDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            orderDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            orderDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            orderDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            orderDetails.Size = new Size(406, 155);
            orderDetails.TabIndex = 0;
            // 
            // priorityDetails
            // 
            priorityDetails.ColumnCount = 2;
            priorityDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            priorityDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            priorityDetails.Controls.Add(priorityOptionsLabel, 0, 0);
            priorityDetails.Controls.Add(deliveryDateLabel, 0, 1);
            priorityDetails.Controls.Add(deliveryDateTimePicker, 1, 1);
            priorityDetails.Controls.Add(deliveryTimeLabel, 0, 2);
            priorityDetails.Controls.Add(deliveryTimeComboBox, 1, 2);
            priorityDetails.Dock = DockStyle.Fill;
            priorityDetails.Location = new Point(420, 0);
            priorityDetails.Margin = new Padding(0);
            priorityDetails.Name = "priorityDetails";
            priorityDetails.RowCount = 4;
            priorityDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            priorityDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            priorityDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            priorityDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            priorityDetails.Size = new Size(421, 155);
            priorityDetails.TabIndex = 1;
            // 
            // itemsPanel
            // 
            itemsPanel.ColumnCount = 1;
            itemsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            itemsPanel.Controls.Add(orderItemsGroupBox, 0, 1);
            itemsPanel.Controls.Add(label1, 0, 0);
            itemsPanel.Dock = DockStyle.Fill;
            itemsPanel.Location = new Point(14, 391);
            itemsPanel.Margin = new Padding(0, 12, 0, 4);
            itemsPanel.Name = "itemsPanel";
            itemsPanel.RowCount = 2;
            itemsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            itemsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            itemsPanel.Size = new Size(841, 238);
            itemsPanel.TabIndex = 6;
            // 
            // orderItemsGroupBox
            // 
            orderItemsGroupBox.Controls.Add(orderItemsListBox);
            orderItemsGroupBox.Dock = DockStyle.Fill;
            orderItemsGroupBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            orderItemsGroupBox.Location = new Point(3, 35);
            orderItemsGroupBox.Margin = new Padding(3, 0, 3, 0);
            orderItemsGroupBox.Name = "orderItemsGroupBox";
            orderItemsGroupBox.Padding = new Padding(9, 0, 9, 11);
            orderItemsGroupBox.Size = new Size(835, 203);
            orderItemsGroupBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // footerPanel
            // 
            footerPanel.ColumnCount = 2;
            footerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            footerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            footerPanel.Controls.Add(buttonsPanel, 0, 1);
            footerPanel.Controls.Add(amountLabel, 1, 0);
            footerPanel.Controls.Add(amountValueLabel, 1, 1);
            footerPanel.Dock = DockStyle.Fill;
            footerPanel.Location = new Point(14, 633);
            footerPanel.Margin = new Padding(0);
            footerPanel.Name = "footerPanel";
            footerPanel.RowCount = 2;
            footerPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            footerPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footerPanel.Size = new Size(841, 89);
            footerPanel.TabIndex = 7;
            // 
            // buttonsPanel
            // 
            buttonsPanel.AutoScroll = true;
            buttonsPanel.Controls.Add(addItemButton);
            buttonsPanel.Controls.Add(removeItemButton);
            buttonsPanel.Controls.Add(clearOrderButton);
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.Location = new Point(0, 31);
            buttonsPanel.Margin = new Padding(0);
            buttonsPanel.Name = "buttonsPanel";
            buttonsPanel.Size = new Size(546, 58);
            buttonsPanel.TabIndex = 0;
            buttonsPanel.WrapContents = false;
            // 
            // PriorityOrdersTab
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(scrollingViewport);
            Margin = new Padding(3, 4, 3, 4);
            Name = "PriorityOrdersTab";
            Size = new Size(869, 733);
            scrollingViewport.ResumeLayout(false);
            rootLayout.ResumeLayout(false);
            topGrid.ResumeLayout(false);
            orderDetails.ResumeLayout(false);
            orderDetails.PerformLayout();
            priorityDetails.ResumeLayout(false);
            priorityDetails.PerformLayout();
            itemsPanel.ResumeLayout(false);
            itemsPanel.PerformLayout();
            orderItemsGroupBox.ResumeLayout(false);
            footerPanel.ResumeLayout(false);
            buttonsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
        private Label selectedOrderLabel;
        private Label idLabel;
        private TextBox idTextBox;
        private Label createdLabel;
        private TextBox createdTextBox;
        private Label statusLabel;
        private ComboBox statusComboBox;
        private Label priorityOptionsLabel;
        private Label deliveryDateLabel;
        private DateTimePicker deliveryDateTimePicker;
        private Label deliveryTimeLabel;
        private ComboBox deliveryTimeComboBox;
        private AddressControl deliveryAddressControl;
        private ListBox orderItemsListBox;
        private Label amountLabel;
        private Label amountValueLabel;
        private Button addItemButton;
        private Button removeItemButton;
        private Button clearOrderButton;
        private Panel scrollingViewport;
        private TableLayoutPanel rootLayout;
        private TableLayoutPanel topGrid;
        private TableLayoutPanel orderDetails;
        private TableLayoutPanel priorityDetails;
        private TableLayoutPanel itemsPanel;
        private Panel orderItemsGroupBox;
        private TableLayoutPanel footerPanel;
        private FlowLayoutPanel buttonsPanel;
        private Label label1;
    }
}
