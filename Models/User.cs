namespace TaskManagement.API.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }

        public int RoleId { get; set; }
        public Role Role { get; set; }

        public ICollection<UserProject> UserProjects { get; set; }
        public ICollection<TaskItem> AssignedTasks { get; set; }
        public ICollection<Comment> Comments { get; set; }
    }
}
