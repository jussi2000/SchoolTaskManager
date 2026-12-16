using Microsoft.EntityFrameworkCore;
using SchoolTaskManagerTAR25.Core.Domain;

namespace SchoolTaskManagerTAR25.Data
{
    public class SchoolTaskManagerContext : DbContext
    {
        public SchoolTaskManagerContext(DbContextOptions<SchoolTaskManagerContext> options)
            : base(options)
        {
        }

        public DbSet<SchoolTask> SchoolTasks { get; set; }
    }
}