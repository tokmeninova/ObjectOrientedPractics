
using System.Drawing;
using System.Windows.Forms;
using ObjectOrientedPractics.View.Controls;

namespace ObjectOrientedPractics.View.Tabs
{
    partial class PriorityOrdersTab
    {
        /// <summary>
        /// Хранит компоненты вкладки.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освобождает ресурсы.
        /// </summary>
        /// <param name="disposing">Флаг освобождения ресурсов.</param>
        protected override void Dispose(bool disposing)
        {
            // Освобождаем компоненты.
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            // Освобождаем ресурсы базового класса.
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary>
        /// Инициализирует элементы управления.
        /// </summary>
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

            orderItemsLabel = new Label();
            orderItemsListBox = new ListBox();

            amountLabel = new Label();
            amountValueLabel = new Label();

            addItemButton = new Button();
            removeItemButton = new Button();
            clearOrderButton = new Button();

            SuspendLayout();

            // selectedOrderLabel
            selectedOrderLabel.AutoSize = true;
            selectedOrderLabel.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            selectedOrderLabel.Location = new Point(15, 15);
            selectedOrderLabel.Name = "selectedOrderLabel";
            selectedOrderLabel.Text = "Selected Order";

            // idLabel
            idLabel.AutoSize = true;
            idLabel.Location = new Point(15, 46);
            idLabel.Name = "idLabel";
            idLabel.Text = "ID:";

            // idTextBox
            idTextBox.Location = new Point(85, 43);
            idTextBox.Name = "idTextBox";
            idTextBox.ReadOnly = true;
            idTextBox.Size = new Size(180, 23);
            idTextBox.TabIndex = 0;

            // createdLabel
            createdLabel.AutoSize = true;
            createdLabel.Location = new Point(15, 77);
            createdLabel.Name = "createdLabel";
            createdLabel.Text = "Created:";

            // createdTextBox
            createdTextBox.Location = new Point(85, 74);
            createdTextBox.Name = "createdTextBox";
            createdTextBox.ReadOnly = true;
            createdTextBox.Size = new Size(180, 23);
            createdTextBox.TabIndex = 1;

            // statusLabel
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(15, 108);
            statusLabel.Name = "statusLabel";
            statusLabel.Text = "Status:";

            // statusComboBox
            statusComboBox.DropDownStyle =
                ComboBoxStyle.DropDownList;
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Location = new Point(85, 105);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.Size = new Size(180, 23);
            statusComboBox.TabIndex = 2;

            // priorityOptionsLabel
            priorityOptionsLabel.AutoSize = true;
            priorityOptionsLabel.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            priorityOptionsLabel.Location =
                new Point(300, 15);
            priorityOptionsLabel.Name =
                "priorityOptionsLabel";
            priorityOptionsLabel.Text = "Priority Options";

            // deliveryDateLabel
            deliveryDateLabel.AutoSize = true;
            deliveryDateLabel.Location =
                new Point(300, 46);
            deliveryDateLabel.Name = "deliveryDateLabel";
            deliveryDateLabel.Text = "Delivery Date:";

            // deliveryDateTimePicker
            deliveryDateTimePicker.Format =
                DateTimePickerFormat.Short;
            deliveryDateTimePicker.Location =
                new Point(405, 43);
            deliveryDateTimePicker.Name =
                "deliveryDateTimePicker";
            deliveryDateTimePicker.Size =
                new Size(170, 23);
            deliveryDateTimePicker.TabIndex = 3;

            // deliveryTimeLabel
            deliveryTimeLabel.AutoSize = true;
            deliveryTimeLabel.Location =
                new Point(300, 77);
            deliveryTimeLabel.Name = "deliveryTimeLabel";
            deliveryTimeLabel.Text = "Delivery Time:";

            // deliveryTimeComboBox
            deliveryTimeComboBox.DropDownStyle =
                ComboBoxStyle.DropDownList;
            deliveryTimeComboBox.FormattingEnabled = true;
            deliveryTimeComboBox.Location =
                new Point(405, 74);
            deliveryTimeComboBox.Name =
                "deliveryTimeComboBox";
            deliveryTimeComboBox.Size =
                new Size(170, 23);
            deliveryTimeComboBox.TabIndex = 4;

            // deliveryAddressControl
            deliveryAddressControl.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;
            deliveryAddressControl.Location =
                new Point(15, 145);
            deliveryAddressControl.Name =
                "deliveryAddressControl";
            deliveryAddressControl.Size =
                new Size(730, 165);
            deliveryAddressControl.TabIndex = 5;

            // orderItemsLabel
            orderItemsLabel.AutoSize = true;
            orderItemsLabel.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            orderItemsLabel.Location =
                new Point(15, 325);
            orderItemsLabel.Name = "orderItemsLabel";
            orderItemsLabel.Text = "Order Items";

            // orderItemsListBox
            orderItemsListBox.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;
            orderItemsListBox.FormattingEnabled = true;
            orderItemsListBox.IntegralHeight = false;
            orderItemsListBox.Location =
                new Point(15, 350);
            orderItemsListBox.Name = "orderItemsListBox";
            orderItemsListBox.Size = new Size(730, 185);
            orderItemsListBox.TabIndex = 6;

            // amountLabel
            amountLabel.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right;
            amountLabel.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            amountLabel.Location =
                new Point(545, 545);
            amountLabel.Name = "amountLabel";
            amountLabel.Size = new Size(200, 20);
            amountLabel.Text = "Amount:";
            amountLabel.TextAlign =
                ContentAlignment.MiddleRight;

            // amountValueLabel
            amountValueLabel.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right;
            amountValueLabel.Font =
                new Font("Segoe UI", 18F, FontStyle.Bold);
            amountValueLabel.Location =
                new Point(495, 565);
            amountValueLabel.Name = "amountValueLabel";
            amountValueLabel.Size = new Size(250, 35);
            amountValueLabel.Text = "0,00";
            amountValueLabel.TextAlign =
                ContentAlignment.MiddleRight;

            // addItemButton
            addItemButton.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left;
            addItemButton.Location =
                new Point(15, 610);
            addItemButton.Name = "addItemButton";
            addItemButton.Size = new Size(105, 30);
            addItemButton.TabIndex = 7;
            addItemButton.Text = "Add Item";
            addItemButton.UseVisualStyleBackColor = true;

            // removeItemButton
            removeItemButton.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Left;
            removeItemButton.Location =
                new Point(130, 610);
            removeItemButton.Name = "removeItemButton";
            removeItemButton.Size = new Size(105, 30);
            removeItemButton.TabIndex = 8;
            removeItemButton.Text = "Remove Item";
            removeItemButton.Enabled = false;
            removeItemButton.UseVisualStyleBackColor = true;

            // clearOrderButton
            clearOrderButton.Anchor =
                AnchorStyles.Bottom |
                AnchorStyles.Right;
            clearOrderButton.Location =
                new Point(640, 610);
            clearOrderButton.Name = "clearOrderButton";
            clearOrderButton.Size = new Size(105, 30);
            clearOrderButton.TabIndex = 9;
            clearOrderButton.Text = "Clear Order";
            clearOrderButton.UseVisualStyleBackColor = true;

            // PriorityOrdersTab
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;

            // Добавляем данные заказа.
            Controls.Add(selectedOrderLabel);
            Controls.Add(idLabel);
            Controls.Add(idTextBox);
            Controls.Add(createdLabel);
            Controls.Add(createdTextBox);
            Controls.Add(statusLabel);
            Controls.Add(statusComboBox);

            // Добавляем параметры доставки.
            Controls.Add(priorityOptionsLabel);
            Controls.Add(deliveryDateLabel);
            Controls.Add(deliveryDateTimePicker);
            Controls.Add(deliveryTimeLabel);
            Controls.Add(deliveryTimeComboBox);

            // Добавляем адрес доставки.
            Controls.Add(deliveryAddressControl);

            // Добавляем список товаров.
            Controls.Add(orderItemsLabel);
            Controls.Add(orderItemsListBox);

            // Добавляем стоимость.
            Controls.Add(amountLabel);
            Controls.Add(amountValueLabel);

            // Добавляем кнопки.
            Controls.Add(addItemButton);
            Controls.Add(removeItemButton);
            Controls.Add(clearOrderButton);

            // Настраиваем вкладку.
            MinimumSize = new Size(600, 540);
            Name = "PriorityOrdersTab";
            Size = new Size(760, 655);

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        /// <summary>
        /// Заголовок заказа.
        /// </summary>
        private Label selectedOrderLabel;

        /// <summary>
        /// Подпись идентификатора.
        /// </summary>
        private Label idLabel;

        /// <summary>
        /// Поле идентификатора.
        /// </summary>
        private TextBox idTextBox;

        /// <summary>
        /// Подпись даты создания.
        /// </summary>
        private Label createdLabel;

        /// <summary>
        /// Поле даты создания.
        /// </summary>
        private TextBox createdTextBox;

        /// <summary>
        /// Подпись статуса.
        /// </summary>
        private Label statusLabel;

        /// <summary>
        /// Список статусов.
        /// </summary>
        private ComboBox statusComboBox;

        /// <summary>
        /// Заголовок параметров доставки.
        /// </summary>
        private Label priorityOptionsLabel;

        /// <summary>
        /// Подпись даты доставки.
        /// </summary>
        private Label deliveryDateLabel;

        /// <summary>
        /// Выбор даты доставки.
        /// </summary>
        private DateTimePicker deliveryDateTimePicker;

        /// <summary>
        /// Подпись времени доставки.
        /// </summary>
        private Label deliveryTimeLabel;

        /// <summary>
        /// Список интервалов доставки.
        /// </summary>
        private ComboBox deliveryTimeComboBox;

        /// <summary>
        /// Элемент управления адресом.
        /// </summary>
        private AddressControl deliveryAddressControl;

        /// <summary>
        /// Заголовок списка товаров.
        /// </summary>
        private Label orderItemsLabel;

        /// <summary>
        /// Список товаров заказа.
        /// </summary>
        private ListBox orderItemsListBox;

        /// <summary>
        /// Подпись стоимости.
        /// </summary>
        private Label amountLabel;

        /// <summary>
        /// Стоимость заказа.
        /// </summary>
        private Label amountValueLabel;

        /// <summary>
        /// Кнопка добавления товара.
        /// </summary>
        private Button addItemButton;

        /// <summary>
        /// Кнопка удаления товара.
        /// </summary>
        private Button removeItemButton;

        /// <summary>
        /// Кнопка очистки заказа.
        /// </summary>
        private Button clearOrderButton;
    }
}
