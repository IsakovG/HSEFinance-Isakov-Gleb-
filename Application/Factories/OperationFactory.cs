using Hse.Finance.Core;

namespace Hse.Finance.Application.Factories;

/// <summary>
/// Статическая фабрика для создания объектов Operation.
/// Гарантирует применение правил валидации при создании.
/// </summary>
public static class OperationFactory
{
    /// <summary>
    /// Создает новый объект операции с валидацией.
    /// </summary>
    /// <param name="type">Тип операции (доход/расход).</param>
    /// <param name="amount">Сумма операции.</param>
    /// <param name="accountId">ID счета.</param>
    /// <param name="categoryId">ID категории.</param>
    /// <param name="description">Описание.</param>
    /// <returns>Корректно созданный объект Operation.</returns>
    /// <exception cref="ArgumentException">Выбрасывается, если сумма операции некорректна.</exception>
    /// private static readonly TimeZoneInfo MoscowTimeZone;
    private static readonly TimeZoneInfo? MoscowTimeZone;
    static OperationFactory()
    {
        try
        {
            // Пытаемся найти тайм-зону
            MoscowTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");
        }
        catch (TimeZoneNotFoundException)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("ПРЕДУПРЕЖДЕНИЕ: Временная зона 'Europe/Moscow' не найдена в системе. Время операций будет сохраняться по Гринвичу (UTC).");
            Console.ResetColor();
        }
    }
    public static Operation Create(OperationType type, decimal amount, Guid accountId, Guid categoryId, string? description)
    {
        //Валидация суммы операции
        if (amount <= 0)
        {
            throw new ArgumentException("Сумма операции должна быть положительным числом.", nameof(amount));
        }

        // Создание объекта
        var operation = new Operation
        {
            Type = type,
            Amount = amount,
            BankAccountId = accountId,
            CategoryId = categoryId,
            Description = description,
            Date = MoscowTimeZone != null ? TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, MoscowTimeZone) : DateTime.UtcNow// Устанавливаем текущее московское время или UTC, если тайм-зона не найдена
        };

        return operation;
    }
}