namespace Hse.Finance.Core;

/// <summary>
/// Представляет категорию для операций (например, "Продукты", "Зарплата").
/// </summary>
public class Category
{
    /// <summary>
    /// Уникальный идентификатор категории.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Название категории.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Тип категории (доход или расход).
    /// </summary>
    public CategoryType Type { get; set; }

    /// <summary>
    /// Пустой конструктор.
    /// </summary>
    public Category() { }

    /// <summary>
    /// Конструктор для удобной инициализации.
    /// </summary>
    public Category(string name, CategoryType type)
    {
        Name = name;
        Type = type;
    }
}