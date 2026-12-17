using SchoolTaskManagerTAR25.Core.Domain;

namespace SchoolTaskManagerTAR25.Models.SchoolTasks
{
    public class SchoolTaskDeleteViewModel
    {
        public Guid? Id { get; set; }
        public string? Title { get; set; }
        public string? Subject { get; set; }
        public DateTime? Deadline { get; set; }
        public SchoolTaskStatus Status { get; set; }
    }
}