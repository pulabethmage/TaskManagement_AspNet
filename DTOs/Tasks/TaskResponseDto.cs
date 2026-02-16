using TaskManagementSaas.Models.Enums;

namespace TaskManagementSaas.DTOs.Tasks
{
    public class TaskResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public TaskItemStatus Status { get; set; }
        public TaskPriority Priority { get; set; }

        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }
        public int? AssignedTo { get; set; }
    }
}
