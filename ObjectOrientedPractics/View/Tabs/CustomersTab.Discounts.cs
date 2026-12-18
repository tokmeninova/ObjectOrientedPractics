using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Enums;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ObjectOrientedPractics.View.Tabs
{
    /// <summary>
    /// Содержит обработчики управления скидками на вкладке покупателей.
    /// Код отделён от CustomersTab.Designer.cs, чтобы дизайнер
    /// не перезаписывал пользовательскую логику.
    /// </summary>
    public partial class CustomersTab
    {
        /// <summary>
        /// Подключает обработчики кнопок и изменения выбора.
        /// Вызывается один раз в конструкторе CustomersTab
        /// после InitializeComponent().
        /// </summary>
        private void InitializeDiscountActions()
        {
            // Реагируем на выбор покупателя.
            СustomersListBox.SelectedIndexChanged +=
                (_, _) => RefreshCustomerDiscounts();

            // Реагируем на выбор скидки.
            DiscountsListBox.SelectedIndexChanged +=
                DiscountsListBox_SelectedIndexChanged;

            // Подключаем кнопки добавления и удаления скидок.
            AddDiscountButton.Click += AddDiscountButton_Click;
            RemoveDiscountButton.Click += RemoveDiscountButton_Click;

            // Устанавливаем правильное начальное состояние.
            RefreshCustomerDiscounts();
        }

        /// <summary>
        /// Отображает скидки выбранного покупателя
        /// и обновляет доступность кнопок.
        /// </summary>
        private void RefreshCustomerDiscounts()
        {
            // Получаем индекс выбранного покупателя.
            int customerIndex = СustomersListBox.SelectedIndex;

            // Запрещаем мерцание списка во время обновления.
            DiscountsListBox.BeginUpdate();

            try
            {
                // Убираем скидки предыдущего покупателя.
                DiscountsListBox.Items.Clear();

                // Если покупатель не выбран, список остаётся пустым.
                if (customerIndex >= 0 && customerIndex < _customers.Count)
                {
                    Customer customer = _customers[customerIndex];

                    // Индексы отображения сохраняют порядок Discounts.
                    foreach (IDiscount discount in customer.Discounts)
                    {
                        DiscountsListBox.Items.Add(discount.Info);
                    }
                }
            }
            finally
            {
                DiscountsListBox.EndUpdate();
            }

            // Пересчитываем доступность кнопок.
            UpdateDiscountButtons();
        }

        /// <summary>
        /// Включает кнопки в зависимости от выбранного покупателя
        /// и типа выделенной скидки.
        /// </summary>
        private void UpdateDiscountButtons()
        {
            // Определяем, выбран ли существующий покупатель.
            int customerIndex = СustomersListBox.SelectedIndex;
            bool hasCustomer = customerIndex >= 0 &&
                               customerIndex < _customers.Count;

            AddDiscountButton.Enabled = hasCustomer;
            RemoveDiscountButton.Enabled = false;

            if (!hasCustomer)
            {
                return;
            }

            // Индекс строки соответствует индексу скидки в коллекции.
            Customer customer = _customers[customerIndex];
            int discountIndex = DiscountsListBox.SelectedIndex;

            if (discountIndex < 0 ||
                discountIndex >= customer.Discounts.Count)
            {
                return;
            }

            // По условию лабораторной накопительную скидку удалять нельзя.
            IDiscount selectedDiscount = customer.Discounts[discountIndex];
            RemoveDiscountButton.Enabled =
                selectedDiscount is not PointsDiscount;
        }

        /// <summary>
        /// Обрабатывает выбор скидки в списке.
        /// </summary>
        private void DiscountsListBox_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            UpdateDiscountButtons();
        }

        /// <summary>
        /// Открывает окно выбора категории и добавляет процентную скидку.
        /// </summary>
        private void AddDiscountButton_Click(
            object? sender, EventArgs e)
        {
            int customerIndex = СustomersListBox.SelectedIndex;

            if (customerIndex < 0 || customerIndex >= _customers.Count)
            {
                return;
            }

            Customer customer = _customers[customerIndex];

            // Окно создаётся программно: отдельный Designer не нужен.
            using Form categoryDialog = new Form
            {
                Text = "Add Discount",
                ClientSize = new Size(380, 165),
                MinimumSize = new Size(396, 204),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false
            };

            Label categoryLabel = new Label
            {
                Text = "Select product category:",
                AutoSize = true,
                Location = new Point(15, 16)
            };

            ComboBox categoryComboBox = new ComboBox
            {
                Name = "CategoryComboBox",
                Location = new Point(15, 46),
                Size = new Size(350, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Показываем все категории существующего перечисления.
            foreach (Category category in Enum.GetValues<Category>())
            {
                categoryComboBox.Items.Add(category);
            }

            categoryComboBox.SelectedIndex = 0;

            Button confirmButton = new Button
            {
                Text = "Add",
                Location = new Point(185, 105),
                Size = new Size(85, 33),
                DialogResult = DialogResult.OK
            };

            Button cancelButton = new Button
            {
                Text = "Cancel",
                Location = new Point(280, 105),
                Size = new Size(85, 33),
                DialogResult = DialogResult.Cancel
            };

            categoryDialog.Controls.Add(categoryLabel);
            categoryDialog.Controls.Add(categoryComboBox);
            categoryDialog.Controls.Add(confirmButton);
            categoryDialog.Controls.Add(cancelButton);
            categoryDialog.AcceptButton = confirmButton;
            categoryDialog.CancelButton = cancelButton;

            if (categoryDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            if (categoryComboBox.SelectedItem is not Category categoryToAdd)
            {
                return;
            }

            // Не допускаем две одинаковые процентные скидки у покупателя.
            foreach (IDiscount discount in customer.Discounts)
            {
                if (discount is PercentDiscount percentDiscount &&
                    percentDiscount.Category == categoryToAdd)
                {
                    MessageBox.Show(
                        "A discount for this category already exists.",
                        "Discounts",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
            }

            // Добавляем скидку только выбранной категории.
            customer.Discounts.Add(new PercentDiscount(categoryToAdd));

            // Обновляем отображение.
            RefreshCustomerDiscounts();
            DiscountsListBox.SelectedIndex =
                DiscountsListBox.Items.Count - 1;
        }

        /// <summary>
        /// Удаляет выбранную процентную скидку.
        /// Накопительную скидку PointsDiscount удалять запрещено.
        /// </summary>
        private void RemoveDiscountButton_Click(
            object? sender, EventArgs e)
        {
            int customerIndex = СustomersListBox.SelectedIndex;

            if (customerIndex < 0 || customerIndex >= _customers.Count)
            {
                return;
            }

            Customer customer = _customers[customerIndex];
            int discountIndex = DiscountsListBox.SelectedIndex;

            if (discountIndex < 0 ||
                discountIndex >= customer.Discounts.Count)
            {
                return;
            }

            IDiscount selectedDiscount = customer.Discounts[discountIndex];

            // Дополнительная проверка не позволяет удалить баллы
            // даже если обработчик вызван программно.
            if (selectedDiscount is PointsDiscount)
            {
                MessageBox.Show(
                    "The points discount cannot be removed.",
                    "Discounts",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Удаляем скидку из модели и сразу обновляем интерфейс.
            customer.Discounts.RemoveAt(discountIndex);
            RefreshCustomerDiscounts();
        }
    }
}
