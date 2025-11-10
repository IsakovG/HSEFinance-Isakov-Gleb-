namespace Hse.Finance.Core;

/// <summary>
/// Представляет банковский счет.
/// </summary>
public class BankAccount
{
    /// <summary>
    /// Уникальный идентификатор счета.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Название счета (например, "Основной счет").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Текущий баланс счета.
    /// </summary>
    public decimal Balance { get; set; }

    /// <summary>
    /// Пустой конструктор для простоты создания.
    /// </summary>
    public BankAccount() { }

    /// <summary>
    /// Конструктор для удобной инициализации.
    /// </summary>
    public BankAccount(string name, decimal initialBalance = 0)
    {
        Name = name;
        Balance = initialBalance;
    }
}