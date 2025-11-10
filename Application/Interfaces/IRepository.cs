using Hse.Finance.Core; // Необходимо для доступа к базовым классам

namespace Hse.Finance.Application.Interfaces;

/// <summary>
/// Обобщенный интерфейс репозитория для работы с сущностями.
/// Определяет базовые операции
/// </summary>
/// <typeparam name="T">Тип сущности (например, BankAccount, Category).</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Получает сущность по ее уникальному идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <returns>Найденная сущность или null, если не найдена.</returns>
    T? GetById(Guid id);

    /// <summary>
    /// Получает все сущности данного типа.
    /// </summary>
    /// <returns>Коллекция всех сущностей.</returns>
    IEnumerable<T> GetAll();

    /// <summary>
    /// Добавляет новую сущность в хранилище.
    /// </summary>
    /// <param name="entity">Сущность для добавления.</param>
    void Add(T entity);

    /// <summary>
    /// Обновляет существующую сущность.
    /// </summary>
    /// <param name="entity">Сущность с обновленными данными.</param>
    void Update(T entity);

    /// <summary>
    /// Удаляет сущность по ее идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности для удаления.</param>
    void Delete(Guid id);
}