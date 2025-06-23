using Conda_AI.Model;
using Conda_AI.Model.Enums;
using Syncfusion.Maui.Scheduler;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conda_AI.Converters
{
    public class AppointmentTaskConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TaskModel task)
            {
                return new SchedulerAppointment
                {
                    Subject = task.Name,
                    StartTime = task.DueDate,
                    Location = task.Location,
                    Notes = task.Description,
                    Background = task.Priority switch
                    {
                        TaskPriority.Hoch => Colors.Red,
                        TaskPriority.Mittel => Colors.Orange,
                        TaskPriority.Gering => Colors.Green,
                        _ => Colors.Gray
                    },
                    Id = task
                };
            }

            return new SchedulerAppointment
            {
                Subject = "Unbekannt",
                StartTime = DateTime.Now,
                Location = "Unbekannt",
                Notes = "Keine Beschreibung verfügbar",
                Background = Colors.Gray,
                Id = null
            };
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is SchedulerAppointment appointmen)
            {
                return new TaskModel
                {
                    Name = appointmen.Subject,
                    DueDate = appointmen.StartTime,
                    Location = appointmen.Location,
                    Description = appointmen.Notes,
                    Priority = TaskPriority.Mittel, // Default priority, can be adjusted as needed
                };
            }

            return new TaskModel
            {
                Name = "Unbekannt",
                DueDate = DateTime.Now,
                Location = "Unbekannt",
                Description = "Keine Beschreibung verfügbar",
                Priority = TaskPriority.Mittel // Default priority, can be adjusted as needed
            };
        }
    }
}
