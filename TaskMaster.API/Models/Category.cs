namespace TaskMaster.API.Models
{
    public class Category
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public required string ApplicationUserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public ICollection<Task> Tasks { get; } = [];
    }
}
