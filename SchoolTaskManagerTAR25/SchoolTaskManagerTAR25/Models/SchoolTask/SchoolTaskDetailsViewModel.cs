using SchoolTaskManagerTAR25.Core.Domain;

namespace SchoolTaskManagerTAR25.Models.SchoolTasks
{
    public class SchoolTaskDetailsViewModel
    {
        public Guid? Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Subject { get; set; }
        public DateTime? Deadline { get; set; }
        public SchoolTaskStatus Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}