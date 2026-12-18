using System;
using System.Drawing;
using System.Windows.Forms;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;

namespace ObjectOrientedPractics.View
{
    /// <summary>
    /// Дополнительная часть OrderControl: отображение Amount,
    /// Discount Amount и Total для выбранного заказа.
    /// </summary>
    public partial class OrderControl
    {
        /// <summary>
        /// Значение применённой скидки.
        /// </summary>
        private Label _discountAmountValueLabel = null!;

        /// <summary>
        /// Итоговая стоимость заказа.
        /// </summary>
        private Label _orderTotalValueLabel = null!;

        /// <summary>
        /// Расширяет существующую панель Amount двумя строками:
        /// Discount Amount и Total. Не изменяет другие элементы заказа.
        /// </summary>
        private void InitializeOrderTotals()
        {
            // У существующей панели только две строки для Amount.
            // Используем её же, чтобы сохранить общий дизайн.
            totalTableLayoutPanel.SuspendLayout();
            try
            {
                // На время перестройки удаляем прежнюю компоновку.
                // Сами amountTitleLabel и amountValueLabel сохраняем.
                totalTableLayoutPanel.Controls.Clear();
                totalTableLayoutPanel.ColumnStyles.Clear();
                totalTableLayoutPanel.RowStyles.Clear();

                // По два элемента в каждой из трёх строк.
                totalTableLayoutPanel.ColumnCount = 2;
                totalTableLayoutPanel.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 60F));
                totalTableLayoutPanel.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 40F));

                totalTableLayoutPanel.RowCount = 3;
                for (int i = 0; i < 3; i++)
                {
                    totalTableLayoutPanel.RowStyles.Add(
                        new RowStyle(SizeType.Percent, 100F / 3F));
                }

                // Сохраняем старые элементы Amount.
                amountTitleLabel.AutoSize = false;
                amountTitleLabel.Dock = DockStyle.Fill;
                amountTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
                amountTitleLabel.Margin = new Padding(3, 0, 0, 0);

                amountValueLabel.AutoSize = false;
                amountValueLabel.Dock = DockStyle.Fill;
                amountValueLabel.TextAlign = ContentAlignment.MiddleRight;
                amountValueLabel.Margin = new Padding(0, 0, 3, 0);

                Label discountAmountTitleLabel = new Label
                {
                    Name = "discountAmountTitleLabel",
                    Text = "Discount Amount:",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = new Padding(3, 0, 0, 0)
                };

                _discountAmountValueLabel = new Label
                {
                    Name = "discountAmountValueLabel",
                    Text = "0,00",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleRight,
                    Margin = new Padding(0, 0, 3, 0)
                };

                Label totalTitleLabel = new Label
                {
                    Name = "totalTitleLabel",
                    Text = "Total:",
                    Dock = DockStyle.Fill,
                    Font = new Font(Font, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = new Padding(3, 0, 0, 0)
                };

                _orderTotalValueLabel = new Label
                {
                    Name = "orderTotalValueLabel",
                    Text = "0,00",
                    Dock = DockStyle.Fill,
                    Font = new Font(Font, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight,
                    Margin = new Padding(0, 0, 3, 0)
                };

                totalTableLayoutPanel.Controls.Add(
                    amountTitleLabel, 0, 0);
                totalTableLayoutPanel.Controls.Add(
                    amountValueLabel, 1, 0);
                totalTableLayoutPanel.Controls.Add(
                    discountAmountTitleLabel, 0, 1);
                totalTableLayoutPanel.Controls.Add(
                    _discountAmountValueLabel, 1, 1);
                totalTableLayoutPanel.Controls.Add(
                    totalTitleLabel, 0, 2);
                totalTableLayoutPanel.Controls.Add(
                    _orderTotalValueLabel, 1, 2);

                // Увеличиваем нижнюю строку основной таблицы,
                // не меняя высоту адреса, списка товаров и статуса.
                // Нехватку места компенсирует строка товаров.
                if (rightTableLayoutPanel.RowStyles.Count > 6)
                {
                    rightTableLayoutPanel.RowStyles[6].Height = 105F;
                }
            }
            finally
            {
                totalTableLayoutPanel.ResumeLayout(true);
            }

            RefreshOrderTotals();
        }

        /// <summary>
        /// Отображает скидку и итоговую стоимость выбранного заказа.
        /// При отсутствии выбора показывает нулевые значения.
        /// </summary>
        private void RefreshOrderTotals()
        {
            // Проверяем, завершена ли инициализация панели.
            if (_discountAmountValueLabel == null ||
                _orderTotalValueLabel == null)
            {
                return;
            }

            Order? order = SelectedOrder;

            // Вычисляем значения из модели Order, не изменяя её.
            double discountAmount = order?.DiscountAmount ?? 0.0;
            double total = order?.Total ?? 0.0;

            _discountAmountValueLabel.Text =
                discountAmount.ToString("N2");

            _orderTotalValueLabel.Text =
                total.ToString("N2");
        }
    }
}
