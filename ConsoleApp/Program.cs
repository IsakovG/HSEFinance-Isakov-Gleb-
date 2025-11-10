using Hse.Finance.Application;
using Hse.Finance.Application.Data;
using Hse.Finance.Application.Interfaces;
using Hse.Finance.Core;
using Microsoft.Extensions.DependencyInjection;

// Настройка DI-контейнера
var services = new ServiceCollection();
services.AddSingleton(typeof(IRepository<>), typeof(InMemoryRepository<>));
services.AddTransient<FinanceService>();
var serviceProvider = services.BuildServiceProvider();

// Получаем экземпляр сервиса из контейнера
var financeService = serviceProvider.GetRequiredService<FinanceService>();
SeedData(financeService);

// Основной цикл приложения
while (true)
{
    PrintMainMenu();
    Console.Write("Выберите раздел: ");
    var choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1": ManageAccounts(financeService); break;
            case "2": ManageCategories(financeService); break;
            case "3": ManageOperations(financeService); break;
            case "0": return;
            default: Console.WriteLine("Неверный ввод."); break;
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\nОШИБКА: {ex.Message}");
        Console.ResetColor();
    }

    Console.WriteLine("\nНажмите любую клавишу для возврата в главное меню...");
    Console.ReadKey();
}

// Меню и логика UI

void PrintMainMenu()
{
    Console.Clear();
    Console.WriteLine("Добро пожаловать в HSE Finance Manager!");
    Console.WriteLine("-------------------------------------------------");
    Console.WriteLine("===== Главное меню =====");
    Console.WriteLine("1. Управление счетами");
    Console.WriteLine("2. Управление категориями");
    Console.WriteLine("3. Финансовые операции");
    Console.WriteLine("0. Выход");
}

// Управление счетами
void ManageAccounts(FinanceService service)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("--- Управление счетами ---");
        Console.WriteLine("1. Показать все счета");
        Console.WriteLine("2. Создать новый счет");
        Console.WriteLine("3. Редактировать счет");
        Console.WriteLine("4. Удалить счет");
        Console.WriteLine("0. Назад в главное меню");
        Console.WriteLine("-------------------------------------------------");
        Console.Write("Ваш выбор: ");

        switch (Console.ReadLine())
        {
            case "1": ShowAllAccounts(service); break;
            case "2": CreateAccount(service); break;
            case "3": EditAccount(service); break;
            case "4": DeleteAccount(service); break;
            case "0": return;
            default: Console.WriteLine("Неверный ввод."); break;
        }
        if (Console.ReadLine() != "0")
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}

void ShowAllAccounts(FinanceService service)
{
    Console.WriteLine("\n--- Ваши счета ---");
    var accounts = service.GetAllAccounts().ToList();
    if (!accounts.Any()) Console.WriteLine("Счетов нет.");
    else accounts.ForEach(a => Console.WriteLine($"ID: {a.Id} | Имя: {a.Name}, Баланс: {a.Balance:C}"));
}

void CreateAccount(FinanceService service)
{
    Console.Write("Введите название нового счета: ");
    var name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name)) { Console.WriteLine("Название не может быть пустым."); return; }

    Console.Write("Введите начальный баланс: ");
    decimal.TryParse(Console.ReadLine(), out var balance);

    service.CreateAccount(name, balance);
    Console.WriteLine("Счет успешно создан!");
}

void EditAccount(FinanceService service)
{
    var account = SelectEntity(service.GetAllAccounts(), "Выберите счет для редактирования:");
    if (account == null) return;

    Console.Write($"Новое название (было: {account.Name}): ");
    var newName = Console.ReadLine();

    Console.Write($"Новый баланс (был: {account.Balance:C}): ");
    if (!decimal.TryParse(Console.ReadLine(), out var newBalance)) { Console.WriteLine("Неверный формат баланса."); return; }

    service.UpdateAccount(account.Id, string.IsNullOrWhiteSpace(newName) ? account.Name : newName, newBalance);
    Console.WriteLine("Счет успешно обновлен!");
}

void DeleteAccount(FinanceService service)
{
    var account = SelectEntity(service.GetAllAccounts(), "Выберите счет для удаления:");
    if (account == null) return;

    Console.Write($"Вы уверены, что хотите удалить счет '{account.Name}'? (д/н): ");
    if (Console.ReadLine()?.ToLower() != "д") { Console.WriteLine("Удаление отменено."); return; }

    service.DeleteAccount(account.Id);
    Console.WriteLine("Счет успешно удален!");
}

// Управление категориями
void ManageCategories(FinanceService service)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("--- Управление категориями ---");
        Console.WriteLine("1. Показать все категории");
        Console.WriteLine("2. Создать новую категорию");
        Console.WriteLine("3. Редактировать категорию");
        Console.WriteLine("4. Удалить категорию");
        Console.WriteLine("0. Назад в главное меню");
        Console.WriteLine("-------------------------------------------------");
        Console.Write("Ваш выбор: ");

        try
        {
            switch (Console.ReadLine())
            {
                case "1": ShowAllCategories(service); break;
                case "2": CreateCategory(service); break;
                case "3": EditCategory(service); break;
                case "4": DeleteCategory(service); break;
                case "0": return;
                default: Console.WriteLine("Неверный ввод."); break;
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nПРЕДУПРЕЖДЕНИЕ: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
        Console.ReadKey();
    }
}

void ShowAllCategories(FinanceService service)
{
    Console.WriteLine("\n--- Список всех категорий ---");
    var categories = service.GetAllCategories().ToList();
    if (!categories.Any())
    {
        Console.WriteLine("Категорий пока нет.");
        return;
    }

    Console.WriteLine("\nКатегории ДОХОДОВ:");
    categories.Where(c => c.Type == CategoryType.Income)
               .ToList()
               .ForEach(c => Console.WriteLine($" - {c.Name}"));

    Console.WriteLine("\nКатегории РАСХОДОВ:");
    categories.Where(c => c.Type == CategoryType.Expense)
               .ToList()
               .ForEach(c => Console.WriteLine($" - {c.Name}"));
}

void CreateCategory(FinanceService service)
{
    Console.Write("\nВведите название новой категории: ");
    var name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name))
    {
        Console.WriteLine("Название не может быть пустым.");
        return;
    }

    Console.WriteLine("Выберите тип категории:");
    Console.WriteLine("1. Доход");
    Console.WriteLine("2. Расход");
    Console.WriteLine("-------------------------------------------------"); Console.Write("Ваш выбор: ");
    var typeChoice = Console.ReadLine();

    CategoryType type;
    if (typeChoice == "1")
    {
        type = CategoryType.Income;
    }
    else if (typeChoice == "2")
    {
        type = CategoryType.Expense;
    }
    else
    {
        Console.WriteLine("Неверный выбор типа.");
        return;
    }

    service.CreateCategory(name, type);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Категория успешно создана!");
    Console.ResetColor();
}

void EditCategory(FinanceService service)
{
    var category = SelectEntity(service.GetAllCategories(), "Выберите категорию для редактирования:");
    if (category == null) return;

    Console.Write($"Введите новое название (было: {category.Name}): ");
    var newName = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(newName))
    {
        Console.WriteLine("Название не может быть пустым. Редактирование отменено.");
        return;
    }

    service.UpdateCategory(category.Id, newName);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Категория успешно обновлена!");
    Console.ResetColor();
}

void DeleteCategory(FinanceService service)
{
    var category = SelectEntity(service.GetAllCategories(), "Выберите категорию для удаления:");
    if (category == null) return;

    Console.Write($"Вы уверены, что хотите удалить категорию '{category.Name}'? Это действие необратимо. (д/н): ");
    if (Console.ReadLine()?.ToLower() != "д")
    {
        Console.WriteLine("Удаление отменено.");
        return;
    }

    service.DeleteCategory(category.Id);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Категория успешно удалена!");
    Console.ResetColor();
}

// Финансовые операции
void ManageOperations(FinanceService service)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("--- Финансовые операции ---");
        Console.WriteLine("1. Добавить расход");
        Console.WriteLine("2. Добавить доход");
        Console.WriteLine("3. Показать операции по счету (с возможностью удаления)");
        Console.WriteLine("0. Назад в главное меню");
        Console.WriteLine("-------------------------------------------------");
        Console.Write("Ваш выбор: ");

        switch (Console.ReadLine())
        {
            case "1": AddTransaction(service, OperationType.Expense); break;
            case "2": AddTransaction(service, OperationType.Income); break;
            case "3": ShowAndManageOperations(service); break;
            case "0": return;
            default: Console.WriteLine("Неверный ввод."); break;
        }
        if (Console.ReadLine() != "0")
        {
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}

void AddTransaction(FinanceService service, OperationType type)
{
    Console.WriteLine($"\n--- Добавление {(type == OperationType.Expense ? "расхода" : "дохода")} ---");
    var account = SelectEntity(service.GetAllAccounts(), "Выберите счет:");
    if (account == null) return;

    var categoryType = type == OperationType.Expense ? CategoryType.Expense : CategoryType.Income;
    var category = SelectEntity(service.GetAllCategories().Where(c => c.Type == categoryType), "Выберите категорию:");
    if (category == null) return;

    Console.Write("Введите сумму: ");
    if (!decimal.TryParse(Console.ReadLine(), out var amount)) { Console.WriteLine("Неверный формат суммы."); return; }

    Console.Write("Введите описание (необязательно): ");
    var description = Console.ReadLine();

    if (type == OperationType.Expense)
        service.AddExpense(account.Id, category.Id, amount, description);
    else
        service.AddIncome(account.Id, category.Id, amount, description);

    Console.WriteLine("Операция успешно добавлена!");
}

void ShowAndManageOperations(FinanceService service)
{
    var account = SelectEntity(service.GetAllAccounts(), "Выберите счет для просмотра операций:");
    if (account == null) return;

    var categoriesById = service.GetAllCategories().ToDictionary(cat => cat.Id);
    var operations = service.GetOperationsForAccount(account.Id).OrderByDescending(op => op.Date).ToList();

    if (!operations.Any()) { Console.WriteLine("Операций нет."); return; }

    Console.WriteLine("\n# | Дата и время       | Сумма      | Категория           | Описание");
    Console.WriteLine("-------------------------------------------------------------------------");
    for (int i = 0; i < operations.Count; i++)
    {
        var op = operations[i];
        var sign = op.Type == OperationType.Expense ? "-" : "+";
        var categoryName = categoriesById.TryGetValue(op.CategoryId, out var category) ? category.Name : "N/A";
        Console.WriteLine($"{i + 1,-2}| {op.Date,-19:g} | {sign}{op.Amount,-10:C} | {categoryName,-19} | {op.Description}");
    }

    Console.Write("\nХотите удалить операцию? Введите ее номер (#) или 0 для отмены: ");
    if (int.TryParse(Console.ReadLine(), out var index) && index > 0 && index <= operations.Count)
    {
        var operationToDelete = operations[index - 1];
        service.DeleteOperation(operationToDelete.Id);
        Console.WriteLine("Операция успешно удалена, баланс счета скорректирован!");
    }
}




// Вспомогательный метод для выбора сущности из списка
T? SelectEntity<T>(IEnumerable<T> items, string prompt) where T : class
{
    Console.WriteLine($"\n{prompt}");
    var list = items.ToList();
    if (!list.Any()) { Console.WriteLine("Нет доступных элементов."); return null; }

    for (int i = 0; i < list.Count; i++)
    {
        var displayName = typeof(T).GetProperty("Name")?.GetValue(list[i]) ?? list[i].ToString();
        Console.WriteLine($"{i + 1}. {displayName}");
    }
    Console.WriteLine("-------------------------------------------------");
    Console.Write("Ваш выбор (0 для отмены): ");
    if (int.TryParse(Console.ReadLine(), out var index) && index > 0 && index <= list.Count)
    {
        return list[index - 1];
    }
    if (index == 0) Console.WriteLine("Отменено.");
    else Console.WriteLine("Неверный выбор.");
    return null;
}

// Метод для создания начальных данных
void SeedData(FinanceService service)
{
    if (!service.GetAllAccounts().Any())
    {
        service.CreateAccount("Карта", 50000);
        service.CreateAccount("Наличные", 15000);
        service.CreateCategory("Зарплата", CategoryType.Income);
        service.CreateCategory("Продукты", CategoryType.Expense);
        service.CreateCategory("Транспорт", CategoryType.Expense);
    }
}