using SchoolTaskManagerTAR25.Core.Domain;
using SchoolTaskManagerTAR25.Core.Dto;

namespace SchoolTaskManagerTAR25.Core.ServiceInterface
{
    public interface ISchoolTaskServices
    {
        Task<SchoolTask> Create(SchoolTaskDto dto);
        Task<SchoolTask> Update(SchoolTaskDto dto);
        Task<SchoolTask> DetailAsync(Guid id);
        Task<SchoolTask> Delete(Guid id);
        Task<SchoolTask> ChangeStatus(Guid id, SchoolTaskStatus status);
        Task<List<SchoolTask>> GetUpcoming(int days);
        Task<List<SchoolTask>> GetByDeadline(DateTime from, DateTime to);
        Task<List<SchoolTask>> GetBySubject(string subject);
        Task<List<SchoolTask>> GetAll();
    }
}