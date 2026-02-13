namespace TaskManagement.API.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public int CreatedBy { get; set; }
        public User Creator { get; set; }

        public ICollection<UserProject> UserProjects { get; set; }
        public ICollection<TaskItem> Tasks { get; set; }
    }
}
