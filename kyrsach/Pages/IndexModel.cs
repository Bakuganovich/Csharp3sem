using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Kyrsach.Models;
using Kyrsach.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Kyrsach.Pages;

public sealed class IndexModel(
    IRepository<TaskItem> repository,
    ILogger<IndexModel> logger) : PageModel
{
    private readonly IRepository<TaskItem> _repository = repository;
    private readonly ILogger<IndexModel> _logger = logger;

    public IReadOnlyList<TaskItem> Tasks { get; private set; } = [];

    public string? ErrorMessage { get; private set; }

    [TempData]
    public string? SuccessMessage { get; set; }

    public int CompletedCount => Tasks.Count(task => task.Status == TaskState.Done);

    public TaskStatistics Statistics => new(Tasks.Count, CompletedCount);

    public void OnGet()
    {
        LoadTasks();
    }

    public IActionResult OnPostCreate(string? title, string? description, DateOnly? dueDate)
    {
        if (!ModelState.IsValid)
        {
            ErrorMessage = "Проверьте корректность введенных данных.";
            LoadTasks();
            return Page();
        }

        if (!TryValidateTask(title, description, TaskState.Todo, out var normalizedTitle, out var normalizedDescription))
        {
            LoadTasks();
            return Page();
        }

        var task = new TaskItem
        {
            Title = normalizedTitle,
            Description = normalizedDescription,
            DueDate = dueDate,
            Status = TaskState.Todo
        };

        try
        {
            _repository.Add(task);
            SuccessMessage = "Задача добавлена.";
            return RedirectToPage();
        }
        catch (Exception exception) when (IsStorageException(exception))
        {
            return ShowStorageError(exception, "сохранить задачу");
        }
    }

    public IActionResult OnPostUpdate(
        Guid id,
        string? title,
        string? description,
        DateOnly? dueDate,
        TaskState status)
    {
        if (!ModelState.IsValid)
        {
            ErrorMessage = "Проверьте корректность введенных данных.";
            LoadTasks();
            return Page();
        }

        if (!TryValidateTask(title, description, status, out var normalizedTitle, out var normalizedDescription))
        {
            LoadTasks();
            return Page();
        }

        try
        {
            var existingTask = _repository.GetById(id);
            if (existingTask is null)
            {
                return ShowError("Задача не найдена. Обновите страницу.");
            }

            var updatedTask = new TaskItem
            {
                Id = existingTask.Id,
                CreatedAt = existingTask.CreatedAt,
                Title = normalizedTitle,
                Description = normalizedDescription,
                DueDate = dueDate,
                Status = status
            };

            if (!_repository.Update(updatedTask))
            {
                return ShowError("Задача не найдена. Обновите страницу.");
            }

            SuccessMessage = "Изменения сохранены.";
            return RedirectToPage();
        }
        catch (Exception exception) when (IsStorageException(exception))
        {
            return ShowStorageError(exception, "обновить задачу");
        }
    }

    public IActionResult OnPostDelete(Guid id)
    {
        try
        {
            if (!_repository.Delete(id))
            {
                return ShowError("Задача не найдена. Обновите страницу.");
            }

            SuccessMessage = "Задача удалена.";
            return RedirectToPage();
        }
        catch (Exception exception) when (IsStorageException(exception))
        {
            return ShowStorageError(exception, "удалить задачу");
        }
    }

    private void LoadTasks()
    {
        try
        {
            Tasks = _repository.GetAll()
                .OrderBy(task => task.Status)
                .ThenBy(task => task.DueDate)
                .ThenBy(task => task.CreatedAt)
                .ToList();
        }
        catch (Exception exception) when (IsStorageException(exception))
        {
            _logger.LogError(exception, "Не удалось загрузить задачи.");
            Tasks = [];
            ErrorMessage = "Не удалось загрузить задачи из файла данных.";
        }
    }

    private bool TryValidateTask(
        string? title,
        string? description,
        TaskState status,
        out string normalizedTitle,
        out string normalizedDescription)
    {
        normalizedTitle = title?.Trim() ?? string.Empty;
        normalizedDescription = description?.Trim() ?? string.Empty;

        if (!Enum.IsDefined(status))
        {
            ErrorMessage = "Выберите корректный статус задачи.";
            return false;
        }

        var task = new TaskItem
        {
            Title = normalizedTitle,
            Description = normalizedDescription,
            Status = status
        };
        var validationResults = new List<ValidationResult>();

        if (Validator.TryValidateObject(
                task,
                new ValidationContext(task),
                validationResults,
                validateAllProperties: true))
        {
            return true;
        }

        ErrorMessage = string.Join(" ", validationResults.Select(result => result.ErrorMessage));
        return false;
    }

    private IActionResult ShowError(string message)
    {
        ErrorMessage = message;
        LoadTasks();
        return Page();
    }

    private IActionResult ShowStorageError(Exception exception, string operation)
    {
        _logger.LogError(exception, "Не удалось {Operation}.", operation);
        return ShowError($"Не удалось {operation}. Проверьте файл data/tasks.json и права доступа.");
    }

    private static bool IsStorageException(Exception exception) =>
        exception is IOException or UnauthorizedAccessException or JsonException;
}
