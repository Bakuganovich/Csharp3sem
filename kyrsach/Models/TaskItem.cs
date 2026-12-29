using System.ComponentModel.DataAnnotations;

namespace Kyrsach.Models;

/// <summary>A task shown and managed by the application.</summary>
public sealed class TaskItem : WorkItem
{
    [Required(ErrorMessage = "Введите название задачи.")]
    [StringLength(100, ErrorMessage = "Название не должно быть длиннее 100 символов.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Описание не должно быть длиннее 500 символов.")]
    public string Description { get; set; } = string.Empty;

    public DateOnly? DueDate { get; set; }

    public TaskState Status { get; set; }

    public override string GetStatusLabel() => GetStatusName(Status);

    public static string GetStatusName(TaskState status) => status switch
    {
        TaskState.Todo => "К выполнению",
        TaskState.InProgress => "В работе",
        TaskState.Done => "Готово",
        _ => "Неизвестно"
    };
}
