using System.ComponentModel.DataAnnotations;

namespace Kyrsach.Models;

public enum TaskState
{
    [Display(Name = "К выполнению")]
    Todo,

    [Display(Name = "В работе")]
    InProgress,

    [Display(Name = "Готово")]
    Done
}
