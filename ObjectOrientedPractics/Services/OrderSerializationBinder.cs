using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Discounts;
using ObjectOrientedPractics.Model.Orders;
using System;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Управляет типами сериализуемых заказов.
    /// </summary>
    public class OrderSerializationBinder : ISerializationBinder
    {
        /// <summary>
        /// Определяет тип объекта при загрузке данных.
        /// </summary>
        /// <param name="assemblyName">Имя сборки.</param>
        /// <param name="typeName">Имя типа.</param>
        /// <returns>Тип объекта.</returns>
        public Type BindToType(
            string? assemblyName,
            string typeName)
        {
            if (typeName == typeof(Order).FullName ||
                typeName == "ObjectOrientedPractics.Model.Order")
            {
                return typeof(Order);
            }

            if (typeName == typeof(PriorityOrder).FullName ||
                typeName == "ObjectOrientedPractics.Model.PriorityOrder")
            {
                return typeof(PriorityOrder);
            }

            if (typeName == typeof(PointsDiscount).FullName ||
                typeName == "ObjectOrientedPractics.Model.PointsDiscount" ||
                typeName == "ObjectOrientedPractics.Model.Discounts.PointsDiscount")
            {
                return typeof(PointsDiscount);
            }

            if (typeName == typeof(PercentDiscount).FullName ||
                typeName == "ObjectOrientedPractics.Model.PercentDiscount" ||
                typeName == "ObjectOrientedPractics.Model.Discounts.PercentDiscount")
            {
                return typeof(PercentDiscount);
            }

            throw new JsonSerializationException(
                "Недопустимый тип объекта: " + typeName);
        }
        /// <summary>
        /// Сохраняет имя разрешённого типа объекта.
        /// </summary>
        /// <param name="serializedType">Тип объекта.</param>
        /// <param name="assemblyName">Имя сборки.</param>
        /// <param name="typeName">Имя типа.</param>
        public void BindToName(
            Type serializedType,
            out string? assemblyName,
            out string? typeName)
        {
            if (serializedType != typeof(Order) &&
                serializedType != typeof(PriorityOrder) &&
                serializedType != typeof(PointsDiscount) &&
                serializedType != typeof(PercentDiscount))
            {
                throw new JsonSerializationException(
                    "Недопустимый тип объекта.");
            }

            assemblyName = null;
            typeName = serializedType.FullName;
        }
    }
}