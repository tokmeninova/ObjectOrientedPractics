
using System.Collections.Generic;

namespace ObjectOrientedPractics.Model
{
    /// <summary>
    /// Определяет общий интерфейс для всех скидок магазина.
    /// </summary>
    public interface IDiscount
    {
        /// <summary>
        /// Возвращает информацию о скидке.
        /// </summary>
        string Info { get; }

        /// <summary>
        /// Рассчитывает скидку без изменения её состояния.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер доступной скидки.</returns>
        double Calculate(List<Item> items);

        /// <summary>
        /// Применяет скидку к товарам.
        /// </summary>
        /// <param name="items">Список товаров.</param>
        /// <returns>Размер применённой скидки.</returns>
        double Apply(List<Item> items);

        /// <summary>
        /// Обновляет скидку после совершения покупки.
        /// </summary>
        /// <param name="items">Приобретённые товары.</param>
        void Update(List<Item> items);
    }
}
