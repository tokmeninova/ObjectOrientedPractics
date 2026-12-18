using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Управляет заказами покупателей.
    /// </summary>
    public partial class OrdersTab : UserControl
    {
        /// <summary>
        /// Список покупателей.
        /// </summary>
        private List<Customer> _customers = new List<Customer>();

        /// <summary>
        /// Список заказов.
        /// </summary>
        private List<Order> _orders = new List<Order>();

        /// <summary>
        /// Флаг обновления интерфейса.
        /// </summary>
        private bool _isUpdatingDetails;

        /// <summary>
        /// Индекс столбца сортировки.
        /// </summary>
        private int _sortColumnIndex = -1;

        /// <summary>
        /// Направление сортировки.
        /// </summary>
        private bool _sortAscending = true;

        /// <summary>
        /// Возвращает или задаёт список покупателей.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Customer> Customers
        {
            get
            {
                return _customers;
            }
            set
            {
                _customers = value ??
                    throw new ArgumentNullException(nameof(value));
                UpdateOrders();
            }
        }

        /// <summary>
        /// Создаёт вкладку заказов.
        /// </summary>
        public OrdersTab()
        {
            InitializeComponent();
            InitializeTotalColumn();
            // Подключаем обработчики.

            ordersDataGridView.ColumnHeaderMouseClick +=
                OrdersDataGridView_ColumnHeaderMouseClick;
            ordersDataGridView.SelectionChanged +=
                OrdersDataGridView_SelectionChanged;
            findTextBox.TextChanged += FindTextBox_TextChanged;
            orderControl1.StatusChanged += OrderControl_StatusChanged;
            showOnlyPriorityOrdersCheckBox.CheckedChanged +=
                ShowOnlyPriorityOrdersCheckBox_CheckedChanged;
        }

        /// <summary>
        /// Обновляет список заказов.
        /// </summary>
        private void UpdateOrders()
        {
            Order.RenumberOrders(_customers);
            _isUpdatingDetails = true;

            try
            {
                // Очищаем предыдущие данные.
                _orders.Clear();
                ordersDataGridView.Rows.Clear();

                // Получаем параметры фильтрации.
                string query = findTextBox.Text.Trim();
                bool onlyPriority = showOnlyPriorityOrdersCheckBox.Checked;

                foreach (Customer customer in _customers)
                {
                    foreach (Order order in customer.Orders)
                    {
                        // Проверяем тип заказа.
                        bool isPriority = order is PriorityOrder;
                        if (onlyPriority && !isPriority)
                        {
                            continue;
                        }

                        string address = order.DeliveryAddress?.ToString() ?? "";

                        // Проверяем соответствие поиску.
                        bool matches = string.IsNullOrEmpty(query) ||
                            (customer.Fullname?.Contains(query,
                                StringComparison.OrdinalIgnoreCase) == true) ||
                            address.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                            order.Status.ToString().Contains(query,
                                StringComparison.OrdinalIgnoreCase);

                        if (!matches)
                        {
                            continue;
                        }

                        // Обозначаем приоритетный заказ.
                        string priorityMark = string.Empty;
                        if (isPriority)
                        {
                            priorityMark = "★";
                        }

                        _orders.Add(order);

                        // Добавляем строку таблицы.
                        int index = ordersDataGridView.Rows.Add(
                            priorityMark,
                            order.Id,
                            order.Created.ToString("dd.MM.yyyy HH:mm"),
                            customer.Fullname,
                            address,
                            order.Amount.ToString("N2"),
                            order.Status.ToString());

                        // Связываем строку с заказом.
                        ordersDataGridView.Rows[index].Tag = order;
                        SetOrderRowTotal(index, order);
                    }
                }

                ordersDataGridView.ClearSelection();
            }
            finally
            {
                _isUpdatingDetails = false;
            }

            // Восстанавливаем сортировку.
            if (_sortColumnIndex >= 0)
            {
                SortOrders();
            }
            else
            {
                ClearOrderDetails();
            }
        }

        /// <summary>
        /// Обновляет данные вкладки.
        /// </summary>
        public void RefreshData()
        {
            UpdateOrders();
        }

        /// <summary>
        /// Выполняет поиск заказов.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void FindTextBox_TextChanged(object? sender, EventArgs e)
        {
            UpdateOrders();
        }

        /// <summary>
        /// Фильтрует приоритетные заказы.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void ShowOnlyPriorityOrdersCheckBox_CheckedChanged(
            object? sender, EventArgs e)
        {
            UpdateOrders();
        }

        /// <summary>
        /// Обрабатывает нажатие заголовка.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OrdersDataGridView_ColumnHeaderMouseClick(
            object? sender, DataGridViewCellMouseEventArgs e)
        {
            // Сортируем только по ID или стоимости.
            if (e.ColumnIndex != idColumn.Index &&
                e.ColumnIndex != amountColumn.Index)
            {
                return;
            }

            // Меняем направление сортировки.
            if (_sortColumnIndex == e.ColumnIndex)
            {
                _sortAscending = !_sortAscending;
            }
            else
            {
                _sortColumnIndex = e.ColumnIndex;
                _sortAscending = true;
            }

            SortOrders();
        }

        /// <summary>
        /// Сортирует заказы.
        /// </summary>
        private void SortOrders()
        {
            if (_sortColumnIndex < 0 || ordersDataGridView.Rows.Count == 0)
            {
                ClearOrderDetails();
                return;
            }

            // Запоминаем выбранный заказ.
            Order? selectedOrder = null;
            if (ordersDataGridView.SelectedRows.Count > 0)
            {
                selectedOrder = ordersDataGridView.SelectedRows[0].Tag as Order;
            }

            _isUpdatingDetails = true;
            try
            {
                // Сортируем по выбранному критерию.
                bool byAmount = _sortColumnIndex == amountColumn.Index;
                ordersDataGridView.Sort(new OrderRowComparer(byAmount, _sortAscending));

                // Обновляем стрелки сортировки.
                idColumn.HeaderCell.SortGlyphDirection = SortOrder.None;
                amountColumn.HeaderCell.SortGlyphDirection = SortOrder.None;
                DataGridViewColumn column = ordersDataGridView.Columns[_sortColumnIndex];
                if (_sortAscending)
                {
                    column.HeaderCell.SortGlyphDirection = SortOrder.Ascending;
                }
                else
                {
                    column.HeaderCell.SortGlyphDirection = SortOrder.Descending;
                }

                // Восстанавливаем выбор заказа.
                ordersDataGridView.ClearSelection();
                if (selectedOrder != null)
                {
                    foreach (DataGridViewRow row in ordersDataGridView.Rows)
                    {
                        if (ReferenceEquals(row.Tag, selectedOrder))
                        {
                            row.Selected = true;
                            break;
                        }
                    }
                }
            }
            finally
            {
                _isUpdatingDetails = false;
            }

            if (ordersDataGridView.SelectedRows.Count > 0 &&
                ordersDataGridView.SelectedRows[0].Tag is Order order)
            {
                ShowOrderDetails(order);
            }
            else
            {
                ClearOrderDetails();
            }
        }

        /// <summary>
        /// Сравнивает заказы при сортировке.
        /// </summary>
        private sealed class OrderRowComparer : IComparer
        {
            /// <summary>
            /// Признак сортировки по стоимости.
            /// </summary>
            private readonly bool _byAmount;

            /// <summary>
            /// Направление сортировки.
            /// </summary>
            private readonly bool _ascending;

            /// <summary>
            /// Создаёт сравниватель заказов.
            /// </summary>
            /// <param name="byAmount">Критерий сортировки.</param>
            /// <param name="ascending">Направление сортировки.</param>
            public OrderRowComparer(bool byAmount, bool ascending)
            {
                _byAmount = byAmount;
                _ascending = ascending;
            }

            /// <summary>
            /// Сравнивает два заказа.
            /// </summary>
            /// <param name="x">Первая строка.</param>
            /// <param name="y">Вторая строка.</param>
            /// <returns>Результат сравнения.</returns>
            public int Compare(object? x, object? y)
            {
                if (x is not DataGridViewRow leftRow ||
                    y is not DataGridViewRow rightRow ||
                    leftRow.Tag is not Order leftOrder ||
                    rightRow.Tag is not Order rightOrder)
                {
                    return 0;
                }

                int result;
                if (_byAmount)
                {
                    result = leftOrder.Amount.CompareTo(rightOrder.Amount);
                }
                else
                {
                    result = leftOrder.Id.CompareTo(rightOrder.Id);
                }

                if (!_ascending)
                {
                    result = -result;
                }

                return result;
            }
        }

        /// <summary>
        /// Обрабатывает выбор заказа.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OrdersDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isUpdatingDetails)
            {
                return;
            }

            // Получаем заказ из выбранной строки.
            if (ordersDataGridView.SelectedRows.Count > 0 &&
                ordersDataGridView.SelectedRows[0].Tag is Order order)
            {
                ShowOrderDetails(order);
            }
            else
            {
                ClearOrderDetails();
            }
        }

        /// <summary>
        /// Показывает выбранный заказ.
        /// </summary>
        /// <param name="order">Выбранный заказ.</param>
        private void ShowOrderDetails(Order order)
        {
            orderControl1.SelectedOrder = order;
        }

        /// <summary>
        /// Очищает сведения о заказе.
        /// </summary>
        private void ClearOrderDetails()
        {
            orderControl1.SelectedOrder = null;
        }

        /// <summary>
        /// Обновляет статус заказа.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OrderControl_StatusChanged(object? sender, EventArgs e)
        {
            if (_isUpdatingDetails)
            {
                return;
            }

            Order? order = orderControl1.SelectedOrder;
            if (order == null)
            {
                return;
            }

            // Обновляем статус соответствующей строки.
            foreach (DataGridViewRow row in ordersDataGridView.Rows)
            {
                if (ReferenceEquals(row.Tag, order))
                {
                    row.Cells[statusColumn.Index].Value = order.Status.ToString();
                    break;
                }
            }

            // Обновляем результаты поиска.
            if (!string.IsNullOrWhiteSpace(findTextBox.Text))
            {
                UpdateOrders();
            }
        }

        /// <summary>
        /// Обрабатывает загрузку вкладки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OrdersTab_Load(object? sender, EventArgs e)
        {
        }

        /// <summary>
        /// Обрабатывает нажатие ячейки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void ordersDataGridView_CellContentClick(
            object? sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
