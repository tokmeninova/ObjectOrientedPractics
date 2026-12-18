
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;
using ObjectOrientedPractics.View.Controls;
using System;
using System.ComponentModel;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Управляет приоритетным заказом.
    /// </summary>
    public partial class PriorityOrdersTab : UserControl
    {
        /// <summary>
        /// Хранит текущий приоритетный заказ.
        /// </summary>
        private PriorityOrder _order = new PriorityOrder();

        /// <summary>
        /// Флаг обновления интерфейса.
        /// </summary>
        private bool _isUpdating;
        /// <summary>
        /// Создаёт вкладку приоритетного заказа.
        /// </summary>
        public PriorityOrdersTab()
        {
            // Инициализируем элементы.
            InitializeComponent();

            // Проверяем режим конструктора.
            if (LicenseManager.UsageMode ==
                LicenseUsageMode.Designtime)
            {
                return;
            }

            // Заполняем списки.
            InitializeLists();

            // Подключаем обработчики.
            InitializeEvents();

            // Отображаем заказ.
            UpdateOrder();
        }

        /// <summary>
        /// Заполняет выпадающие списки.
        /// </summary>
        private void InitializeLists()
        {
            // Очищаем список статусов.
            statusComboBox.Items.Clear();

            // Добавляем статусы заказа.
            foreach (OrderStatus status in
                Enum.GetValues(typeof(OrderStatus)))
            {
                statusComboBox.Items.Add(status);
            }

            // Очищаем список интервалов.
            deliveryTimeComboBox.Items.Clear();

            // Добавляем интервалы доставки.
            foreach (string interval in
                PriorityOrder.DeliveryTimeIntervals)
            {
                deliveryTimeComboBox.Items.Add(interval);
            }

            // Отображаем названия товаров.
            orderItemsListBox.DisplayMember =
                nameof(Item.Name);
        }

        /// <summary>
        /// Подключает обработчики событий.
        /// </summary>
        private void InitializeEvents()
        {
            // Подключаем изменение статуса.
            statusComboBox.SelectedIndexChanged +=
                StatusComboBox_SelectedIndexChanged;

            // Подключаем изменение даты.
            deliveryDateTimePicker.ValueChanged +=
                DeliveryDateTimePicker_ValueChanged;

            // Подключаем изменение времени.
            deliveryTimeComboBox.SelectedIndexChanged +=
                DeliveryTimeComboBox_SelectedIndexChanged;

            // Подключаем добавление товара.
            addItemButton.Click += AddItemButton_Click;

            // Подключаем удаление товара.
            removeItemButton.Click += RemoveItemButton_Click;

            // Подключаем очистку заказа.
            clearOrderButton.Click += ClearOrderButton_Click;

            // Подключаем выбор товара.
            orderItemsListBox.SelectedIndexChanged +=
                OrderItemsListBox_SelectedIndexChanged;
        }
        private void UpdateOrder()
        {
            // Блокируем обработчики.
            _isUpdating = true;

            try
            {
                // Отображаем идентификатор.
                idTextBox.Text = _order.Id.ToString();

                // Отображаем дату создания.
                createdTextBox.Text =
                    _order.Created.ToString("dd.MM.yyyy HH:mm");

                // Отображаем статус.
                statusComboBox.SelectedItem = _order.Status;

                // Отображаем дату доставки.
                deliveryDateTimePicker.Value =
                    _order.DeliveryDate;

                // Отображаем время доставки.
                deliveryTimeComboBox.SelectedItem =
                    _order.DeliveryTime;

                // Передаём адрес доставки.
                deliveryAddressControl.Address =
                    _order.DeliveryAddress;
                // Обновляем товары.
                UpdateItemsList();
            }
            finally
            {
                // Возобновляем обработку событий.
                _isUpdating = false;
            }
        }

        /// <summary>
        /// Обновляет список товаров.
        /// </summary>
        private void UpdateItemsList()
        {
            // Останавливаем перерисовку.
            orderItemsListBox.BeginUpdate();

            try
            {
                // Очищаем отображаемый список.
                orderItemsListBox.Items.Clear();

                // Добавляем товары заказа.
                foreach (Item item in _order.Items)
                {
                    orderItemsListBox.Items.Add(item);
                }
            }
            finally
            {
                // Возобновляем перерисовку.
                orderItemsListBox.EndUpdate();
            }

            // Обновляем стоимость.
            UpdateAmount();

            // Обновляем кнопки.
            UpdateButtons();
        }

        /// <summary>
        /// Обновляет стоимость заказа.
        /// </summary>
        private void UpdateAmount()
        {
            // Отображаем общую стоимость.
            amountValueLabel.Text =
                _order.Amount.ToString("N2");
        }

        /// <summary>
        /// Обновляет доступность кнопок.
        /// </summary>
        private void UpdateButtons()
        {
            // Проверяем наличие выбранного товара.
            removeItemButton.Enabled =
                orderItemsListBox.SelectedIndex >= 0;
        }

        /// <summary>
        /// Изменяет статус заказа.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void StatusComboBox_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            // Пропускаем обновление интерфейса.
            if (_isUpdating)
            {
                return;
            }

            // Проверяем выбранный статус.
            if (statusComboBox.SelectedItem is OrderStatus status)
            {
                // Сохраняем статус.
                _order.Status = status;
            }
        }

        /// <summary>
        /// Изменяет дату доставки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void DeliveryDateTimePicker_ValueChanged(
            object? sender, EventArgs e)
        {
            // Пропускаем обновление интерфейса.
            if (_isUpdating)
            {
                return;
            }

            // Сохраняем дату доставки.
            _order.DeliveryDate =
                deliveryDateTimePicker.Value;
        }

        /// <summary>
        /// Изменяет время доставки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void DeliveryTimeComboBox_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            // Пропускаем обновление интерфейса.
            if (_isUpdating)
            {
                return;
            }

            // Проверяем выбранный интервал.
            if (deliveryTimeComboBox.SelectedItem is string time)
            {
                // Сохраняем время доставки.
                _order.DeliveryTime = time;
            }
        }

        /// <summary>
        /// Добавляет случайный товар.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void AddItemButton_Click(
            object? sender, EventArgs e)
        {
            // Создаём случайный товар.
            Item item = ItemFactory.CreateRandomItem();

            // Добавляем товар в заказ.
            _order.Items.Add(item);

            // Обновляем список.
            UpdateItemsList();

            // Выбираем добавленный товар.
            orderItemsListBox.SelectedIndex =
                _order.Items.Count - 1;
        }

        /// <summary>
        /// Удаляет выбранный товар.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void RemoveItemButton_Click(
            object? sender, EventArgs e)
        {
            // Получаем индекс товара.
            int index = orderItemsListBox.SelectedIndex;

            // Проверяем наличие выбора.
            if (index < 0 || index >= _order.Items.Count)
            {
                return;
            }

            // Удаляем товар.
            _order.Items.RemoveAt(index);

            // Обновляем список.
            UpdateItemsList();

            // Проверяем наличие товаров.
            if (_order.Items.Count == 0)
            {
                return;
            }

            // Проверяем границы списка.
            if (index >= _order.Items.Count)
            {
                index = _order.Items.Count - 1;
            }

            // Восстанавливаем выбор.
            orderItemsListBox.SelectedIndex = index;
        }

        /// <summary>
        /// Создаёт новый пустой заказ.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void ClearOrderButton_Click(
            object? sender, EventArgs e)
        {
            // Создаём новый заказ.
            _order = new PriorityOrder();

            // Обновляем интерфейс.
            UpdateOrder();
        }

        /// <summary>
        /// Обрабатывает выбор товара.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OrderItemsListBox_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            // Обновляем доступность кнопок.
            UpdateButtons();
        }
    }
}
