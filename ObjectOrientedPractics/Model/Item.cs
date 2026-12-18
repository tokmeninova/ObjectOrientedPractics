
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model;

using Newtonsoft.Json;
using ObjectOrientedPractics.Model.Enums;

/// <summary>
/// Хранит данные о товаре.
/// </summary>
public class Item : ICloneable, IEquatable<Item>, IComparable<Item>
{
    /// <summary>
    /// Идентификатор товара.
    /// </summary>
    private int _id;

    /// <summary>
    /// Название товара.
    /// </summary>
    private string _name;

    /// <summary>
    /// Описание товара.
    /// </summary>
    private string _info;

    /// <summary>
    /// Стоимость товара.
    /// </summary>
    private double _cost;

    /// <summary>
    /// Возвращает ID товара.
    /// </summary>
    public int Id
    {
        get
        {
            return _id;
        }
    }

    /// <summary>
    /// Изменяет ID товара.
    /// </summary>
    /// <param name="id">Новый ID.</param>
    internal void SetId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        _id = id;
    }

    /// <summary>
    /// Категория товара.
    /// </summary>
    public Category Category { get; set; }

    /// <summary>
    /// Название товара до 200 символов.
    /// </summary>
    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            ValueValidator.AssertStringOnLength(
                value, 200, nameof(Name));

            _name = value;
        }
    }

    /// <summary>
    /// Описание товара до 1000 символов.
    /// </summary>
    public string Info
    {
        get
        {
            return _info;
        }
        set
        {
            ValueValidator.AssertStringOnLength(
                value, 1000, nameof(Info));

            _info = value;
        }
    }

    /// <summary>
    /// Стоимость товара от 0 до 100000.
    /// </summary>
    public double Cost
    {
        get
        {
            return _cost;
        }
        set
        {
            if (value < 0 || value > 100000)
            {
                throw new ArgumentException(
                    "Cost must be in range[0, 100 000]");
            }

            _cost = value;
        }
    }

    /// <summary>
    /// Создаёт товар с новым ID.
    /// </summary>
    public Item()
    {
        _id = IdGenerator.GetNextId();
    }

    /// <summary>
    /// Создаёт товар с указанными данными.
    /// </summary>
    /// <param name="name">Название.</param>
    /// <param name="info">Описание.</param>
    /// <param name="cost">Стоимость.</param>
    /// <param name="category">Категория.</param>
    public Item(
        string name,
        string info,
        double cost,
        Category category)
    {
        Name = name;
        Info = info;
        Cost = cost;
        Category = category;

        _id = IdGenerator.GetNextId();
    }

    /// <summary>
    /// Восстанавливает товар из JSON.
    /// </summary>
    /// <param name="id">Сохранённый ID.</param>
    /// <param name="name">Название товара.</param>
    /// <param name="info">Описание товара.</param>
    /// <param name="cost">Стоимость товара.</param>
    /// <param name="category">Категория товара.</param>
    [JsonConstructor]
    public Item(
        int id,
        string name,
        string info,
        double cost,
        Category category)
    {
        // Проверяем идентификатор.
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        // Восстанавливаем данные товара.
        _id = id;
        Name = name;
        Info = info;
        Cost = cost;
        Category = category;

        // Учитываем сохранённый ID.
        IdGenerator.RegisterExistingId(id);
    }
    /// <summary>
    /// Создает копию товара.
    /// </summary>
    /// <returns>Копия объекта Item.</returns>
    public object Clone()
    {
        return MemberwiseClone();
    }

    /// <summary>
    /// Возвращает название товара.
    /// </summary>
    /// <returns>Название товара.</returns>
    public override string ToString()
    {
        return Name;
    }

    /// <summary>
    /// Сравнивает текущий товар с другим товаром.
    /// </summary>
    /// <param name="other">Другой товар.</param>
    /// <returns>True, если товары равны.</returns>
    public bool Equals(Item? other)
    {
        if (other == null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Id == other.Id;
    }
    /// <summary>
    /// Сравнивает текущий объект с другим объектом.
    /// </summary>
    /// <param name="obj">Объект для сравнения.</param>
    /// <returns>True, если объекты равны.</returns>
    public override bool Equals(object? obj)
    {
        if (obj is not Item)
        {
            return false;
        }

        return Equals((Item)obj);
    }
    /// <summary>
    /// Возвращает хеш-код товара.
    /// </summary>
    /// <returns>Хеш-код товара.</returns>
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
    /// <summary>
    /// Сравнивает товары по стоимости.
    /// </summary>
    /// <param name="other">Другой товар.</param>
    /// <returns>Результат сравнения товаров.</returns>
    public int CompareTo(Item? other)
    {
        if (other == null)
        {
            return 1;
        }

        return Cost.CompareTo(other.Cost);
    }
}
