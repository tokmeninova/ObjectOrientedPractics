using System;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Дополнительная часть вкладки заказов.
    /// Добавляет столбец итоговой стоимости после скидки.
    /// </summary>
    public partial class OrdersTab
    {
        /// <summary>
        /// Столбец итоговой стоимости заказа.
        /// </summary>
        private DataGridViewTextBoxColumn _totalColumn = null!;

        /// <summary>
        /// Добавляет столбец Total в существующую таблицу заказов.
        /// Вызывается один раз в конструкторе после InitializeComponent().
        /// </summary>
        private void InitializeTotalColumn()
        {
            // Предотвращаем создание одинаковых столбцов.
            if (ordersDataGridView.Columns.Contains("totalColumn"))
            {
                _totalColumn = (DataGridViewTextBoxColumn)
                    ordersDataGridView.Columns["totalColumn"]!;

                return;
            }

            // Создаём обычный текстовый столбец.
            _totalColumn = new DataGridViewTextBoxColumn
            {
                Name = "totalColumn",
                HeaderText = "Total",
                ReadOnly = true,
                MinimumWidth = 65,
                FillWeight = 25F,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };

            // ВАЖНО: добавляем столбец в конец коллекции, чтобы не
            // менять порядок семи значений в существующем Rows.Add().
            ordersDataGridView.Columns.Add(_totalColumn);

            // Но на экране Total находится между Amount и Order Status.
            // DisplayIndex влияет только на отображение, не на индекс данных.
            _totalColumn.DisplayIndex = statusColumn.DisplayIndex;
        }

        /// <summary>
        /// Записывает итоговую стоимость в строку нового заказа.
        /// </summary>
        /// <param name="rowIndex">Индекс созданной строки.</param>
        /// <param name="order">Заказ, связанный со строкой.</param>
        private void SetOrderRowTotal(int rowIndex, Order order)
        {
            // Не обновляем таблицу до создания столбца.
            if (_totalColumn == null)
            {
                return;
            }

            // Total уже учитывает DiscountAmount в модели Order.
            ordersDataGridView.Rows[rowIndex]
                .Cells[_totalColumn.Index].Value =
                    order.Total.ToString("N2");
        }
    }
}
