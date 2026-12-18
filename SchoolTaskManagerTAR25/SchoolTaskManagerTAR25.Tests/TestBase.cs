using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SchoolTaskManagerTAR25.ApplicationServices.Services;
using SchoolTaskManagerTAR25.Core.ServiceInterface;
using SchoolTaskManagerTAR25.Data;

namespace SchoolTaskManagerTAR25.Tests
{
    public abstract class TestBase
    {
        protected IServiceProvider ServiceProvider { get; }

        protected TestBase()
        {
            var services = new ServiceCollection();

            services.AddDbContext<SchoolTaskManagerContext>(options =>
                options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

            services.AddScoped<ISchoolTaskServices, SchoolTaskServices>();

            ServiceProvider = services.BuildServiceProvider();
        }

        protected T Svc<T>() where T : class
        {
            return ServiceProvider.GetRequiredService<T>();
        }
    }
}
