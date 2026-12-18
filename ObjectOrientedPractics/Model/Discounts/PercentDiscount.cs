using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ObjectOrientedPractics.Model.Enums;

namespace ObjectOrientedPractics.Model.Discounts
{
    /// <summary>
    /// Реализует накопительную процентную скидку на одну категорию товаров.
    /// Начальная скидка равна 1%, за каждые 1000 рублей покупок
    /// этой категории она увеличивается на 1%, но не превышает 10%.
    /// </summary>
    public class PercentDiscount : IDiscount, IComparable<PercentDiscount>
    {
        /// <summary>
        /// Хранит общую стоимость предыдущих покупок подходящей категории.
        /// Decimal используется для аккуратного подсчёта денежных порогов.
        /// </summary>
        private decimal _totalPurchases;

        /// <summary>
        /// Хранит текущий процент скидки.
        /// </summary>
        private int _percent = 1;

        /// <summary>
        /// Возвращает и задаёт категорию товаров, для которой действует скидка.
        /// Изменение категории извне запрещено.
        /// </summary>
        [JsonProperty]
        public Category Category { get; private set; }

        /// <summary>
        /// Возвращает текущий процент скидки (от 1 до 10).
        /// Изменение извне запрещено.
        /// </summary>
        [JsonProperty]
        public int Percent
        {
            get
            {
                return _percent;
            }
            private set
            {
                if (value < 1 || value > 10)
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }

                _percent = value;
            }
        }

        /// <summary>
        /// Возвращает сумму предыдущих покупок подходящей категории.
        /// Эта сумма используется для увеличения процента скидки.
        /// </summary>
        [JsonProperty]
        public decimal TotalPurchases
        {
            get
            {
                return _totalPurchases;
            }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value));
                }

                _totalPurchases = value;
            }
        }

        /// <summary>
        /// Возвращает текст для отображения скидки в интерфейсе.
        /// </summary>
        public string Info
        {
            get
            {
                return $"Процентная «{Category}» - {Percent}%";
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="PercentDiscount"/>
        /// для указанной категории с начальной скидкой 1%.
        /// </summary>
        /// <param name="category">Категория товаров, участвующих в скидке.</param>
        public PercentDiscount(Category category)
        {
            Category = category;
            Percent = 1;
            TotalPurchases = 0;
        }

        /// <summary>
        /// Рассчитывает скидку для товаров нужной категории,
        /// не изменяя её процент и историю покупок.
        /// </summary>
        /// <param name="items">Список товаров для расчёта.</param>
        /// <returns>Размер доступной скидки в рублях.</returns>
        public double Calculate(List<Item> items)
        {
            decimal amount = CalculateCategoryAmount(items);

            // На товары других категорий скидка не распространяется.
            decimal discount = amount * Percent / 100m;

            return (double)discount;
        }

        /// <summary>
        /// Применяет текущий процент скидки к подходящим товарам.
        /// Процент увеличивается только в методе Update().
        /// </summary>
        /// <param name="items">Список покупаемых товаров.</param>
        /// <returns>Размер применённой скидки в рублях.</returns>
        public double Apply(List<Item> items)
        {
            return Calculate(items);
        }

        /// <summary>
        /// Учитывает новую покупку и увеличивает процент скидки:
        /// на 1% за каждые накопленные 1000 рублей подходящей категории.
        /// </summary>
        /// <param name="items">Список товаров совершённой покупки.</param>
        public void Update(List<Item> items)
        {
            // Суммируем только товары той категории, для которой
            // создан именно этот объект процентной скидки.
            decimal amount = CalculateCategoryAmount(items);
            TotalPurchases += amount;

            // Начальные 1% + 1% за каждые полные 1000 рублей.
            // Уже после 9000 рублей скидка достигает максимальных 10%.
            if (TotalPurchases >= 9000m)
            {
                Percent = 10;
            }
            else
            {
                Percent = 1 + (int)(TotalPurchases / 1000m);
            }
        }

        /// <summary>
        /// Суммирует стоимость товаров только выбранной категории.
        /// </summary>
        /// <param name="items">Список товаров для подсчёта.</param>
        /// <returns>Стоимость подходящих товаров без скидки.</returns>
        private decimal CalculateCategoryAmount(List<Item> items)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            decimal total = 0;

            foreach (Item item in items)
            {
                if (item.Category == Category)
                {
                    total += (decimal)item.Cost;
                }
            }

            return total;
        }


        /// <summary>
        /// Сравнивает процентные скидки по величине процента.
        /// </summary>
        /// <param name="other">Другая процентная скидка.</param>
        /// <returns>
        /// Отрицательное число, если процент меньше;
        /// ноль, если проценты равны;
        /// положительное число, если процент больше.
        /// </returns>
        public int CompareTo(PercentDiscount? other)
        {
            if (other == null)
            {
                return 1;
            }

            return Percent.CompareTo(other.Percent);
        }

    }
}
