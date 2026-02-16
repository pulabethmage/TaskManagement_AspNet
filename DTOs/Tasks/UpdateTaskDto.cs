using TaskManagementSaas.Models.Enums;

namespace TaskManagementSaas.DTOs.Tasks
{
    public class UpdateTaskDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }

        public TaskItemStatus? Status { get; set; }
        public TaskPriority? Priority { get; set; }

        public DateTime? DueDate { get; set; }
        public int? AssignedTo { get; set; }
    }
}
