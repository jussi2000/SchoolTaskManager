using Microsoft.EntityFrameworkCore;
using SchoolTaskManagerTAR25.Core.Domain;
using SchoolTaskManagerTAR25.Core.Dto;
using SchoolTaskManagerTAR25.Core.ServiceInterface;
using SchoolTaskManagerTAR25.Data;

namespace SchoolTaskManagerTAR25.ApplicationServices.Services
{
    public class SchoolTaskServices : ISchoolTaskServices
    {
        private readonly SchoolTaskManagerContext _context;

        public SchoolTaskServices(SchoolTaskManagerContext context)
        {
            _context = context;
        }

        // kontrollib kohustuslikke andmeid, kasutavad Create ja Update
        private static void Validate(SchoolTaskDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Pealkiri on kohustuslik.");

            if (string.IsNullOrWhiteSpace(dto.Subject))
                throw new ArgumentException("Aine on kohustuslik.");

            if (dto.Deadline == null || dto.Deadline.Value.Date < DateTime.Today)
                throw new ArgumentException("Tähtaeg ei tohi olla minevikus.");
        }

        public async Task<SchoolTask> Create(SchoolTaskDto dto)
        {
            Validate(dto);

            SchoolTask domain = new SchoolTask();

            domain.Id = Guid.NewGuid();
            domain.Title = dto.Title!.Trim();
            domain.Description = dto.Description;
            domain.Subject = dto.Subject!.Trim();
            domain.Deadline = dto.Deadline;
            domain.Status = SchoolTaskStatus.ToDo;
            domain.CreatedAt = DateTime.Now;
            domain.ModifiedAt = DateTime.Now;

            await _context.SchoolTasks.AddAsync(domain);
            await _context.SaveChangesAsync();

            return domain;
        }

        public async Task<SchoolTask> Update(SchoolTaskDto dto)
        {
            Validate(dto);

            var domain = await _context.SchoolTasks
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (domain == null)
                throw new KeyNotFoundException("Ülesannet ei leitud.");

            domain.Title = dto.Title!.Trim();
            domain.Description = dto.Description;
            domain.Subject = dto.Subject!.Trim();
            domain.Deadline = dto.Deadline;
            domain.Status = dto.Status;
            domain.ModifiedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return domain;
        }

        public async Task<SchoolTask> DetailAsync(Guid id)
        {
            var result = await _context.SchoolTasks
                .FirstOrDefaultAsync(x => x.Id == id);

            if (result == null)
                throw new KeyNotFoundException("Ülesannet ei leitud.");

            return result;
        }

        public async Task<SchoolTask> Delete(Guid id)
        {
            var result = await DetailAsync(id);

            _context.SchoolTasks.Remove(result);
            await _context.SaveChangesAsync();

            return result;
        }

        // muudab ainult olekut (ToDo / InProgress / Done)
        public async Task<SchoolTask> ChangeStatus(Guid id, SchoolTaskStatus status)
        {
            var domain = await DetailAsync(id);

            domain.Status = status;
            domain.ModifiedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return domain;
        }

        // lähenevad tähtajad: ainult need, mis pole veel tehtud
        public async Task<List<SchoolTask>> GetUpcoming(int days)
        {
            var from = DateTime.Today;
            var to = from.AddDays(days);

            return await _context.SchoolTasks
                .Where(x => x.Status != SchoolTaskStatus.Done
                         && x.Deadline >= from
                         && x.Deadline <= to)
                .OrderBy(x => x.Deadline)
                .ToListAsync();
        }

        public async Task<List<SchoolTask>> GetByDeadline(DateTime from, DateTime to)
        {
            return await _context.SchoolTasks
                .Where(x => x.Deadline >= from && x.Deadline <= to)
                .OrderBy(x => x.Deadline)
                .ToListAsync();
        }

        public async Task<List<SchoolTask>> GetBySubject(string subject)
        {
            return await _context.SchoolTasks
                .Where(x => x.Subject == subject)
                .OrderBy(x => x.Deadline)
                .ToListAsync();
        }
        public async Task<List<SchoolTask>> GetAll()
        {
            return await _context.SchoolTasks
                .OrderBy(x => x.Deadline)
                .ToListAsync();
        }
    }
}