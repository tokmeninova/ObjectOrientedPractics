using ObjectOrientedPractics.Model.Enums;
using System;
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model.Orders
{
    /// <summary>
    /// Хранит данные о приоритетном заказе.
    /// </summary>
    public class PriorityOrder : Order
    {
        /// <summary>
        /// Хранит допустимые интервалы времени доставки.
        /// </summary>
        private static readonly string[] _deliveryTimeIntervals =
        {
            "9:00 - 11:00",
            "11:00 - 13:00",
            "13:00 - 15:00",
            "15:00 - 17:00",
            "17:00 - 19:00",
            "19:00 - 21:00"
        };

        /// <summary>
        /// Хранит желаемую дату доставки.
        /// </summary>
        private DateTime _deliveryDate = DateTime.Today;

        /// <summary>
        /// Хранит желаемое время доставки.
        /// </summary>
        private string _deliveryTime = "9:00 - 11:00";

        /// <summary>
        /// Возвращает допустимые интервалы времени доставки.
        /// </summary>
        public static IReadOnlyList<string> DeliveryTimeIntervals
        {
            get
            {
                // Возвращаем коллекцию только для чтения.
                return Array.AsReadOnly(_deliveryTimeIntervals);
            }
        }

        /// <summary>
        /// Возвращает и задаёт желаемую дату доставки.
        /// </summary>
        public DateTime DeliveryDate
        {
            get
            {
                // Возвращаем дату доставки.
                return _deliveryDate;
            }
            set
            {
                // Сохраняем дату без времени.
                _deliveryDate = value.Date;
            }
        }

        /// <summary>
        /// Возвращает и задаёт желаемое время доставки.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Указан недопустимый интервал доставки.
        /// </exception>
        public string DeliveryTime
        {
            get
            {
                // Возвращаем время доставки.
                return _deliveryTime;
            }
            set
            {
                // Проверяем допустимость интервала.
                if (Array.IndexOf(
                    _deliveryTimeIntervals, value) == -1)
                {
                    // Сообщаем о недопустимом значении.
                    throw new ArgumentException(
                        "Недопустимое время доставки.",
                        nameof(DeliveryTime));
                }

                // Сохраняем время доставки.
                _deliveryTime = value;
            }
        }

        /// <summary>
        /// Создаёт приоритетный заказ
        /// со значениями по умолчанию.
        /// </summary>
        public PriorityOrder() : base()
        {
        }

        /// <summary>
        /// Создаёт приоритетный заказ.
        /// </summary>
        /// <param name="status">Статус.</param>
        /// <param name="deliveryAddress">Адрес.</param>
        /// <param name="items">Товары.</param>
        /// <param name="deliveryDate">Дата доставки.</param>
        /// <param name="deliveryTime">Время доставки.</param>
        public PriorityOrder(
            OrderStatus status,
            Address deliveryAddress,
            List<Item> items,
            DateTime deliveryDate,
            string deliveryTime)
            : base(status, deliveryAddress, items)
        {
            // Задаём дату доставки.
            DeliveryDate = deliveryDate;

            // Задаём время доставки.
            DeliveryTime = deliveryTime;
        }
    }
}
