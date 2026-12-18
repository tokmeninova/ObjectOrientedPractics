using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model.Orders;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View
{
    /// <summary>
    /// Отображает данные выбранного заказа.
    /// </summary>
    public partial class OrderControl : UserControl
    {
        /// <summary>
        /// Выбранный приоритетный заказ.
        /// </summary>
        private PriorityOrder? _selectedPriorityOrder;

        /// <summary>
        /// Выбранный заказ.
        /// </summary>
        private Order? _selectedOrder;

        /// <summary>
        /// Флаг обновления интерфейса.
        /// </summary>
        private bool _isUpdatingDetails;

        /// <summary>
        /// Событие изменения статуса заказа.
        /// </summary>
        public event EventHandler? StatusChanged;

        /// <summary>
        /// Возвращает или задаёт выбранный заказ.
        /// </summary>
        public Order? SelectedOrder
        {
            get
            {
                // Возвращаем заказ.
                return _selectedOrder;
            }
            set
            {
                // Сохраняем заказ.
                _selectedOrder = value;

                // Обновляем сведения.
                UpdateDetails();
                RefreshOrderTotals();
            }
        }

        /// <summary>
        /// Создаёт элемент управления заказом.
        /// </summary>
        public OrderControl()
        {
            // Создаём элементы интерфейса.
            InitializeComponent();
            InitializeOrderTotals();
            // Добавляем интервалы доставки.
            foreach (string interval in
                PriorityOrder.DeliveryTimeIntervals)
            {
                deliveryTimeComboBox.Items.Add(interval);
            }

            // Добавляем статусы заказа.
            foreach (OrderStatus status in
                Enum.GetValues<OrderStatus>())
            {
                statusComboBox.Items.Add(status);
            }

            // Подключаем изменение времени.
            deliveryTimeComboBox.SelectedIndexChanged +=
                DeliveryTimeComboBox_SelectedIndexChanged;

            // Подключаем изменение статуса.
            statusComboBox.SelectedIndexChanged +=
                StatusComboBox_SelectedIndexChanged;
        }

        /// <summary>
        /// Обновляет параметры доставки.
        /// </summary>
        /// <param name="order">Выбранный заказ.</param>
        private void UpdatePriorityOptions(Order? order)
        {
            // Проверяем тип заказа.
            if (order is PriorityOrder priorityOrder)
            {
                // Сохраняем приоритетный заказ.
                _selectedPriorityOrder = priorityOrder;

                // Показываем время доставки.
                deliveryTimeComboBox.SelectedItem =
                    priorityOrder.DeliveryTime;
            }
            else
            {
                // Сбрасываем выбранный заказ.
                _selectedPriorityOrder = null;

                // Сбрасываем интервал.
                deliveryTimeComboBox.SelectedIndex = -1;
            }

            // Обновляем видимость панели.
            SetPriorityOptionsVisibility(
                _selectedPriorityOrder != null);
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
            if (_isUpdatingDetails)
            {
                return;
            }

            // Проверяем наличие заказа.
            if (_selectedPriorityOrder == null)
            {
                return;
            }

            // Проверяем выбранный интервал.
            if (deliveryTimeComboBox.SelectedItem is string time)
            {
                // Сохраняем время доставки.
                _selectedPriorityOrder.DeliveryTime = time;
            }
        }

        /// <summary>
        /// Показывает сведения о выбранном заказе.
        /// </summary>
        private void UpdateDetails()
        {
            // Блокируем обработчики.
            _isUpdatingDetails = true;

            try
            {
                // Очищаем идентификатор.
                idTextBox.Clear();

                // Очищаем дату.
                createdTextBox.Clear();

                // Сбрасываем статус.
                statusComboBox.SelectedIndex = -1;

                // Очищаем таблицу товаров.
                orderItemsDataGridView.Rows.Clear();

                // Сбрасываем стоимость.
                amountValueLabel.Text = "0,00";

                // Обновляем доступность элементов.
                SetOrderDetailsAvailability(
                    _selectedOrder != null);

                // Обновляем параметры доставки.
                UpdatePriorityOptions(_selectedOrder);

                // Проверяем наличие заказа.
                if (_selectedOrder == null)
                {
                    return;
                }

                // Получаем выбранный заказ.
                Order order = _selectedOrder;

                // Показываем идентификатор.
                idTextBox.Text = order.Id.ToString();

                // Показываем дату создания.
                createdTextBox.Text =
                    order.Created.ToString("dd.MM.yyyy HH:mm");

                // Показываем статус.
                statusComboBox.SelectedItem = order.Status;

                // Показываем адрес доставки.
                deliveryAddressControl.Address =
                    order.DeliveryAddress;

                // Создаём словарь товаров.
                Dictionary<Item, int> quantities =
                    new Dictionary<Item, int>();

                // Перебираем товары заказа.
                foreach (Item item in order.Items)
                {
                    // Проверяем наличие товара.
                    if (quantities.ContainsKey(item))
                    {
                        // Увеличиваем количество.
                        quantities[item]++;
                    }
                    else
                    {
                        // Добавляем товар.
                        quantities.Add(item, 1);
                    }
                }

                // Заполняем таблицу товаров.
                foreach (KeyValuePair<Item, int> entry
                    in quantities)
                {
                    // Получаем товар.
                    Item item = entry.Key;

                    // Получаем количество.
                    int quantity = entry.Value;

                    // Добавляем строку.
                    orderItemsDataGridView.Rows.Add(
                        item.Name,
                        quantity,
                        item.Cost.ToString("N2"),
                        (item.Cost * quantity).ToString("N2"));
                }

                // Показываем стоимость.
                amountValueLabel.Text =
                    order.Amount.ToString("N2");

                // Снимаем выделение.
                orderItemsDataGridView.ClearSelection();
            }
            finally
            {
                // Возобновляем обработку событий.
                _isUpdatingDetails = false;
            }
        }

        /// <summary>
        /// Изменяет статус заказа.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void StatusComboBox_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            // Проверяем возможность изменения.
            if (_isUpdatingDetails || _selectedOrder == null)
            {
                return;
            }

            // Проверяем выбранный статус.
            if (statusComboBox.SelectedItem is OrderStatus status)
            {
                // Сохраняем статус.
                _selectedOrder.Status = status;

                // Вызываем событие изменения.
                StatusChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}