using TaskManagementSaas.Models.Enums;

namespace TaskManagement.API.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public int? AssignedTo { get; set; }
        public User? AssignedUser { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }

}
