using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using ObjectOrientedPractics.Model;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Управляет типами сериализуемых заказов.
    /// </summary>
    public class OrderSerializationBinder : ISerializationBinder
    {
        /// <summary>
        /// Возвращает тип объекта.
        /// </summary>
        /// <param name="assemblyName">Имя сборки.</param>
        /// <param name="typeName">Имя типа.</param>
        /// <returns>Тип заказа.</returns>
        public Type BindToType(
            string? assemblyName, string typeName)
        {
            // Проверяем тип обычного заказа.
            if (typeName == typeof(Order).FullName)
            {
                return typeof(Order);
            }

            // Проверяем тип приоритетного заказа.
            if (typeName == typeof(PriorityOrder).FullName)
            {
                return typeof(PriorityOrder);
            }

            // Запрещаем неизвестный тип.
            throw new JsonSerializationException(
                "Недопустимый тип объекта.");
        }

        /// <summary>
        /// Сохраняет имя типа объекта.
        /// </summary>
        /// <param name="serializedType">Тип объекта.</param>
        /// <param name="assemblyName">Имя сборки.</param>
        /// <param name="typeName">Имя типа.</param>
        public void BindToName(
            Type serializedType,
            out string? assemblyName,
            out string? typeName)
        {
            // Проверяем допустимость типа.
            if (serializedType != typeof(Order) &&
                serializedType != typeof(PriorityOrder))
            {
                throw new JsonSerializationException(
                    "Недопустимый тип объекта.");
            }

            // Не сохраняем имя сборки.
            assemblyName = null;

            // Сохраняем полное имя типа.
            typeName = serializedType.FullName;
        }
    }
}