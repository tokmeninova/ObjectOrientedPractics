using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Управляет выбором, расчётом и применением скидок покупателя.
    /// </summary>
    public partial class CartsTab
    {
        /// <summary>Покупатель, скидки которого отображаются в списке.</summary>
        private Customer? _discountsSelectedCustomer;

        /// <summary>Признак завершения инициализации скидок.</summary>
        private bool _discountsUiReady;

        /// <summary>Признак программного обновления списка скидок.</summary>
        private bool _updatingDiscounts;

        /// <summary>
        /// Настраивает существующие элементы интерфейса и подключает события.
        /// </summary>
        private void InitializeDiscountControls()
        {
            if (_discountsUiReady)
            {
                return;
            }

            discountsCheckedListBox.DisplayMember = nameof(IDiscount.Info);
            discountsCheckedListBox.CheckOnClick = true;
            discountsCheckedListBox.ItemCheck -= DiscountsCheckedListBox_ItemCheck;
            discountsCheckedListBox.ItemCheck += DiscountsCheckedListBox_ItemCheck;

            _discountsUiReady = true;
            RefreshDiscountsAndTotals();
        }
        
        /// <summary>
        /// Обновляет список скидок и сохраняет отметки для текущего покупателя.
        /// Новые скидки отмечаются автоматически.
        /// </summary>
        private void RefreshDiscountsAndTotals()
        {
            if (!_discountsUiReady || _updatingDiscounts)
            {
                return;
            }

            bool sameCustomer = ReferenceEquals(
                CurrentCustomer, _discountsSelectedCustomer);
            HashSet<IDiscount> displayed = new HashSet<IDiscount>(ReferenceEqualityComparer.Instance);
            HashSet<IDiscount> selected = new HashSet<IDiscount>(ReferenceEqualityComparer.Instance);

            if (sameCustomer)
            {
                foreach (object item in discountsCheckedListBox.Items)
                {
                    if (item is IDiscount discount)
                    {
                        displayed.Add(discount);
                    }
                }

                foreach (object item in discountsCheckedListBox.CheckedItems)
                {
                    if (item is IDiscount discount)
                    {
                        selected.Add(discount);
                    }
                }
            }

            _updatingDiscounts = true;
            discountsCheckedListBox.BeginUpdate();
            try
            {
                // Повторное заполнение обновляет строки Info после начисления скидок.
                discountsCheckedListBox.Items.Clear();
                _discountsSelectedCustomer = CurrentCustomer;

                if (CurrentCustomer != null && CurrentCustomer.Discounts != null)
                {
                    foreach (IDiscount discount in CurrentCustomer.Discounts)
                    {
                        if (discount == null)
                        {
                            continue;
                        }

                        bool isChecked = !sameCustomer ||
                            !displayed.Contains(discount) || selected.Contains(discount);
                        discountsCheckedListBox.Items.Add(discount, isChecked);
                    }
                }
            }
            finally
            {
                discountsCheckedListBox.EndUpdate();
                _updatingDiscounts = false;
            }

            UpdateDiscountPreview();
        }

        /// <summary>Пересчитывает суммы при изменении флажка скидки.</summary>
        private void DiscountsCheckedListBox_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            if (!_discountsUiReady || _updatingDiscounts)
            {
                return;
            }

            // ItemCheck происходит до изменения состояния элемента.
            UpdateDiscountPreview(e.Index, e.NewValue);
        }

        /// <summary>
        /// Рассчитывает скидку без списания баллов и показывает итоговую стоимость.
        /// </summary>
        /// <param name="changedIndex">Индекс изменяемого флажка или -1.</param>
        /// <param name="newState">Новое состояние изменяемого флажка.</param>
        private void UpdateDiscountPreview(int changedIndex = -1,
            CheckState newState = CheckState.Unchecked)
        {
            if (!_discountsUiReady || _updatingDiscounts)
            {
                return;
            }

            double amount = CurrentCustomer?.Cart.Amount ?? 0.0;
            double discountAmount = 0.0;
            bool valid = true;

            if (CurrentCustomer != null)
            {
                List<Item> items = CurrentCustomer.Cart.Items;
                for (int i = 0; i < discountsCheckedListBox.Items.Count; i++)
                {
                    bool isChecked = i == changedIndex
                        ? newState == CheckState.Checked
                        : discountsCheckedListBox.GetItemChecked(i);

                    if (isChecked && discountsCheckedListBox.Items[i] is IDiscount discount)
                    {
                        double calculated = discount.Calculate(items);
                        if (!double.IsFinite(calculated) || calculated < 0.0)
                        {
                            valid = false;
                            break;
                        }
                        discountAmount += calculated;
                    }
                }
            }

            if (!valid || !double.IsFinite(discountAmount) || discountAmount > amount + 0.000001)
            {
                discountAmountValueLabel.Text = "—";
                totalValueLabel.Text = "—";
                return;
            }

            discountAmountValueLabel.Text = discountAmount.ToString("N2");
            totalValueLabel.Text = Math.Max(0.0, amount - discountAmount).ToString("N2");
        }

        /// <summary>
        /// Применяет выбранные скидки и начисляет накопления по всем скидкам.
        /// </summary>
        /// <param name="order">Заказ с уже заполненным списком товаров.</param>
        private void ApplySelectedDiscountsToOrder(Order order)
        {
            if (CurrentCustomer == null || !_discountsUiReady)
            {
                throw new InvalidOperationException("Не удалось определить скидки покупателя.");
            }

            List<Item> orderedItems = order.Items;
            List<IDiscount> selected = new List<IDiscount>();
            double expectedDiscount = 0.0;

            // Сначала проверяем все выбранные скидки без изменения их состояния.
            foreach (object item in discountsCheckedListBox.CheckedItems)
            {
                if (item is IDiscount discount)
                {
                    double calculated = discount.Calculate(orderedItems);
                    if (!double.IsFinite(calculated) || calculated < 0.0)
                    {
                        throw new InvalidOperationException("Некорректная сумма скидки.");
                    }
                    expectedDiscount += calculated;
                    selected.Add(discount);
                }
            }

            if (!double.IsFinite(expectedDiscount) || expectedDiscount > order.Amount + 0.000001)
            {
                throw new InvalidOperationException("Сумма скидок превышает стоимость заказа. Снимите лишние отметки.");
            }

            double totalDiscount = 0.0;
            foreach (IDiscount discount in selected)
            {
                double applied = discount.Apply(orderedItems);
                if (!double.IsFinite(applied) || applied < 0.0 ||
                    applied > order.Amount - totalDiscount + 0.000001)
                {
                    throw new InvalidOperationException("Некорректная сумма применённой скидки.");
                }
                totalDiscount += applied;
            }

            order.DiscountAmount = Math.Min(order.Amount, totalDiscount);

            // Начисления выполняются для всех скидок, даже неотмеченных.
            foreach (IDiscount discount in CurrentCustomer.Discounts)
            {
                discount.Update(orderedItems);
            }

            RefreshDiscountsAndTotals();
        }
    }
}
