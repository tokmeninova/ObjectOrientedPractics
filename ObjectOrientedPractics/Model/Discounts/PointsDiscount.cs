using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Реализует накопительную скидку.
    /// </summary>
    public class PointsDiscount : IDiscount, IComparable<PointsDiscount>
    {
        /// <summary>
        /// Хранит текущее количество накопленных баллов.
        /// </summary>
        private int _points;

        /// <summary>
        /// Возвращает число накопленных баллов.
        /// Изменять количество баллов извне нельзя.
        /// </summary>
        [JsonProperty]
        public int Points
        {
            get
            {
                return _points;
            }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value));
                }

                _points = value;
            }
        }
        /// <summary>
        /// Возвращает описание накопительной скидки для отображения в интерфейсе.
        /// </summary>
        public string Info
        {
            get
            {
                return $"Накопительная – {Points} баллов";
            }
        }

        /// <summary>
        /// Создаёт экземпляр класса <see cref="PointsDiscount"/> без накопленных баллов.
        /// </summary>
        public PointsDiscount()
        {
            Points = 0;
        }

        /// <summary>
        /// Рассчитывает размер доступной скидки, не изменяя накопленные баллы.
        /// </summary>
        /// <param name="items">Список товаров, для которых вычисляется скидка.</param>
        /// <returns>Доступная скидка в рублях с ограничением в 30% стоимости товаров.</returns>
        public double Calculate(List<Item> items)
        {
            double amount = CalculateItemsAmount(items);

            // Скидка не может превышать 30% суммы товаров.
            // Баллы целочисленные, поэтому максимальное число используемых
            // баллов округляем вниз, чтобы не превысить ограничение.
            double maximumDiscount = Math.Floor(amount * 0.30);

            // Доступная скидка ограничена также накопленными баллами.
            return Math.Min(Points, maximumDiscount);
        }

        /// <summary>
        /// Применяет доступную скидку и списывает использованные баллы.
        /// </summary>
        /// <param name="items">Список товаров, на которые распространяется скидка.</param>
        /// <returns>Фактический размер применённой скидки в рублях.</returns>
        public double Apply(List<Item> items)
        {
            // Используем тот же расчёт, что и при предварительном просмотре.
            double discount = Calculate(items);

            // Списываем только реально использованные баллы.
            Points -= checked((int)discount);

            return discount;
        }

        /// <summary>
        /// Начисляет баллы после покупки в размере 10% стоимости товаров.
        /// Дробное количество начисляемых баллов округляется вверх.
        /// </summary>
        /// <param name="items">Список приобретённых товаров.</param>
        public void Update(List<Item> items)
        {
            double amount = CalculateItemsAmount(items);

           
            int earnedPoints = checked((int)Math.Ceiling(amount * 0.10));

            // Баллы начисляются даже при покупке без применения скидки.
            Points = checked(Points + earnedPoints);
        }

        /// <summary>
        /// Вычисляет общую стоимость товаров без применения скидок.
        /// </summary>
        /// <param name="items">Список товаров для суммирования стоимости.</param>
        /// <returns>Общая стоимость товаров в рублях.</returns>
        private static double CalculateItemsAmount(List<Item> items)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            double amount = 0;

            foreach (Item item in items)
            {
                amount += item.Cost;
            }

            return amount;
        }


        /// <summary>
        /// Сравнивает накопительные скидки по количеству баллов.
        /// </summary>
        /// <param name="other">Другая накопительная скидка.</param>
        /// <returns>
        /// Отрицательное число, если баллов меньше;
        /// ноль, если количество баллов одинаковое;
        /// положительное число, если баллов больше.
        /// </returns>
        public int CompareTo(PointsDiscount? other)
        {
            if (other == null)
            {
                return 1;
            }

            return Points.CompareTo(other.Points);
        }

    }
}
