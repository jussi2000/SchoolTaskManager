using System.ComponentModel.DataAnnotations;
using SchoolTaskManagerTAR25.Core.Domain;

namespace SchoolTaskManagerTAR25.Models.SchoolTasks
{
    public class SchoolTaskCreateUpdateViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Pealkiri on kohustuslik.")]
        [StringLength(100, ErrorMessage = "Pealkiri võib olla kuni 100 märki.")]
        public string? Title { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Aine on kohustuslik.")]
        public string? Subject { get; set; }

        [Required(ErrorMessage = "Tähtaeg on kohustuslik.")]
        [DataType(DataType.Date)]
        public DateTime? Deadline { get; set; }

        public SchoolTaskStatus Status { get; set; }
    }
}