using System.Reflection;
using Hse.Finance.Application.Interfaces;

namespace Hse.Finance.Application.Data;

/// <summary>
/// Реализация репозитория, которая хранит данные в оперативной памяти
/// Данные теряются после перезапуска приложения
/// </summary>
public class InMemoryRepository<T> : IRepository<T> where T : class
{
    // Используем словарь для быстрого доступа по ключу
    private readonly Dictionary<Guid, T> _storage = [];

    private readonly PropertyInfo _idProperty = typeof(T).GetProperty("Id")
        ?? throw new InvalidOperationException($"Тип {typeof(T).Name} не содержит публичного свойства 'Id'.");

    private Guid GetId(T entity) => (Guid)_idProperty.GetValue(entity)!;

    public void Add(T entity)
    {
        _storage.Add(GetId(entity), entity);
    }

    public T? GetById(Guid id)
    {
        return _storage.TryGetValue(id, out var entity) ? entity : null;
    }

    public IEnumerable<T> GetAll()
    {
        return [.. _storage.Values];
    }

    public void Update(T entity)
    {
        var id = GetId(entity);
        if (_storage.ContainsKey(id))
        {
            _storage[id] = entity;
        }
    }

    public void Delete(Guid id)
    {
        _storage.Remove(id);
    }
}