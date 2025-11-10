namespace Hse.Finance.Core;

/// <summary>
/// Представляет одну финансовую операцию (доход или расход).
/// </summary>
public class Operation
{
    /// <summary>
    /// Уникальный идентификатор операции.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Тип операции (доход или расход).
    /// </summary>
    public OperationType Type { get; set; }

    /// <summary>
    /// Сумма операции. Всегда положительная.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Дата и время совершения операции.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Необязательное описание операции.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// ID счета, к которому относится операция.
    /// </summary>
    public Guid BankAccountId { get; set; }

    /// <summary>
    /// ID категории, к которой относится операция.
    /// </summary>
    public Guid CategoryId { get; set; }
}