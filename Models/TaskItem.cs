namespace TaskManagement.API.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; }

        public int? AssignedTo { get; set; }
        public User AssignedUser { get; set; }

        public ICollection<Comment> Comments { get; set; }
    }
}
