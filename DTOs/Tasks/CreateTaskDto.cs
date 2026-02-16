using TaskManagementSaas.Models.Enums;

namespace TaskManagementSaas.DTOs.Tasks
{
    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }
        public int? AssignedTo { get; set; }
    }
}
