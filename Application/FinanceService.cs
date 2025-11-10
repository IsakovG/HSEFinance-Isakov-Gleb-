using Hse.Finance.Application.Interfaces;
using Hse.Finance.Application.Factories;
using Hse.Finance.Core;

namespace Hse.Finance.Application;

/// <summary>
/// Реализует паттерн "Фасад".
/// Предоставляет простой и единый интерфейс для управления финансами,
/// скрывая логику взаимодействия с репозиториями и фабриками.
/// </summary>
public class FinanceService
{
    private readonly IRepository<BankAccount> _accountRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IRepository<Operation> _operationRepository;

    public FinanceService(
        IRepository<BankAccount> accountRepository,
        IRepository<Category> categoryRepository,
        IRepository<Operation> operationRepository)
    {
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _operationRepository = operationRepository;
    }

    public BankAccount CreateAccount(string name, decimal initialBalance = 0)
    {
        var account = new BankAccount(name, initialBalance);
        _accountRepository.Add(account);
        return account;
    }

    public BankAccount? GetAccount(Guid id) => _accountRepository.GetById(id);
    public IEnumerable<BankAccount> GetAllAccounts() => _accountRepository.GetAll();

    public Category CreateCategory(string name, CategoryType type)
    {
        var category = new Category(name, type);
        _categoryRepository.Add(category);
        return category;
    }

    public IEnumerable<Category> GetAllCategories() => _categoryRepository.GetAll();


    /// <summary>
    /// Проводит операцию расхода.
    /// </summary>
    public void AddExpense(Guid accountId, Guid categoryId, decimal amount, string? description)
    {
        var account = GetAccountOrThrow(accountId);

        if (account.Balance < amount)
        {
            throw new InvalidOperationException("На счете недостаточно средств для совершения операции.");
        }

        var expense = OperationFactory.Create(OperationType.Expense, amount, accountId, categoryId, description);

        // Обновляем баланс и сохраняем изменения
        account.Balance -= amount;

        _operationRepository.Add(expense);
        _accountRepository.Update(account);
    }

    /// <summary>
    /// Проводит операцию дохода.
    /// </summary>
    public void AddIncome(Guid accountId, Guid categoryId, decimal amount, string? description)
    {
        var account = GetAccountOrThrow(accountId);

        var income = OperationFactory.Create(OperationType.Income, amount, accountId, categoryId, description);

        account.Balance += amount;

        _operationRepository.Add(income);
        _accountRepository.Update(account);
    }

    public IEnumerable<Operation> GetOperationsForAccount(Guid accountId)
    {
        return _operationRepository.GetAll().Where(op => op.BankAccountId == accountId);
    }



    /// <summary>
    /// Подсчет разницы доходов и расходов за период (пример опциональной функциональности).
    /// </summary>
    public decimal GetTurnover(DateTime startDate, DateTime endDate)
    {
        var operationsInPeriod = _operationRepository.GetAll()
            .Where(op => op.Date >= startDate && op.Date <= endDate);

        var totalIncome = operationsInPeriod
            .Where(op => op.Type == OperationType.Income)
            .Sum(op => op.Amount);

        var totalExpense = operationsInPeriod
            .Where(op => op.Type == OperationType.Expense)
            .Sum(op => op.Amount);

        return totalIncome - totalExpense;
    }


    /// <summary>
    /// Вспомогательный метод, чтобы не дублировать код проверки на null.
    /// </summary>
    private BankAccount GetAccountOrThrow(Guid accountId)
    {
        var account = _accountRepository.GetById(accountId);
        return account ?? throw new InvalidOperationException($"Счет с ID {accountId} не найден.");
    }

    public void UpdateAccount(Guid id, string newName, decimal newBalance)
    {
        var account = GetAccountOrThrow(id);
        account.Name = newName;
        account.Balance = newBalance;
        _accountRepository.Update(account);
    }

    public void DeleteAccount(Guid id)
    {
        GetAccountOrThrow(id); // Проверяем, что счет существует
        _accountRepository.Delete(id);
    }

    public Category? GetCategory(Guid id) => _categoryRepository.GetById(id);

    public void UpdateCategory(Guid id, string newName)
    {
        var category = _categoryRepository.GetById(id);
        if (category == null) throw new InvalidOperationException($"Категория с ID {id} не найдена.");

        category.Name = newName;
        _categoryRepository.Update(category);
    }

    public void DeleteCategory(Guid id)
    {
        var isUsed = _operationRepository.GetAll().Any(op => op.CategoryId == id);
        if (isUsed)
        {
            throw new InvalidOperationException("Нельзя удалить категорию, так как она используется в операциях.");
        }

        _categoryRepository.Delete(id);
    }

    public void DeleteOperation(Guid operationId)
    {
        var operation = _operationRepository.GetById(operationId);
        if (operation == null)
        {
            throw new InvalidOperationException("Операция не найдена.");
        }

        // При удалении операции нужно откатить изменение баланса
        var account = GetAccountOrThrow(operation.BankAccountId);

        if (operation.Type == OperationType.Expense)
        {
            // Если удаляем расход, деньги должны вернуться на счет
            account.Balance += operation.Amount;
        }
        else // OperationType.Income
        {
            // Если удаляем доход, деньги должны списаться со счета
            account.Balance -= operation.Amount;
        }

        _accountRepository.Update(account);
        _operationRepository.Delete(operationId);
    }
}

