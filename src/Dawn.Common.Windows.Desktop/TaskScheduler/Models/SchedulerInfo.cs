using Microsoft.Win32.TaskScheduler;

namespace Dawn.Common.Windows.Desktop.TaskScheduler.Models;

public record SchedulerInfo(string Name, TaskRunLevel RunLevel, string? ExecutablePath, string? Arguments, DateTime RegistrationDate, bool IsEnabled);

