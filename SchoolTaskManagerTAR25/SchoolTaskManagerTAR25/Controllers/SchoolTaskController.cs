using Microsoft.AspNetCore.Mvc;
using SchoolTaskManagerTAR25.Core.Domain;
using SchoolTaskManagerTAR25.Core.Dto;
using SchoolTaskManagerTAR25.Core.ServiceInterface;
using SchoolTaskManagerTAR25.Models.SchoolTasks;

namespace SchoolTaskManagerTAR25.Controllers
{
    public class SchoolTaskController : Controller
    {
        private readonly ISchoolTaskServices _schoolTaskServices;

        public SchoolTaskController(ISchoolTaskServices schoolTaskServices)
        {
            _schoolTaskServices = schoolTaskServices;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? subject)
        {
            List<SchoolTask> tasks;

            if (string.IsNullOrWhiteSpace(subject))
                tasks = await _schoolTaskServices.GetAll();
            else
                tasks = await _schoolTaskServices.GetBySubject(subject.Trim());

            ViewData["Subject"] = subject;

            var result = tasks.Select(x => new SchoolTaskIndexViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Subject = x.Subject,
                Deadline = x.Deadline,
                Status = x.Status
            }).ToList();

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Upcoming(int days = 7)
        {
            var tasks = await _schoolTaskServices.GetUpcoming(days);

            ViewData["Days"] = days;

            var result = tasks.Select(x => new SchoolTaskIndexViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Subject = x.Subject,
                Deadline = x.Deadline,
                Status = x.Status
            }).ToList();

            return View("Index", result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new SchoolTaskCreateUpdateViewModel
            {
                Deadline = DateTime.Today.AddDays(1)
            };

            return View("CreateUpdate", vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SchoolTaskCreateUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("CreateUpdate", vm);

            try
            {
                await _schoolTaskServices.Create(ToDto(vm));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("CreateUpdate", vm);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            try
            {
                var task = await _schoolTaskServices.DetailAsync(id);

                var vm = new SchoolTaskCreateUpdateViewModel
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    Subject = task.Subject,
                    Deadline = task.Deadline,
                    Status = task.Status
                };

                return View("CreateUpdate", vm);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Update(SchoolTaskCreateUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("CreateUpdate", vm);

            try
            {
                await _schoolTaskServices.Update(ToDto(vm));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("CreateUpdate", vm);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var task = await _schoolTaskServices.DetailAsync(id);

                var vm = new SchoolTaskDetailsViewModel
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    Subject = task.Subject,
                    Deadline = task.Deadline,
                    Status = task.Status,
                    CreatedAt = task.CreatedAt,
                    ModifiedAt = task.ModifiedAt
                };

                return View(vm);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var task = await _schoolTaskServices.DetailAsync(id);

                var vm = new SchoolTaskDeleteViewModel
                {
                    Id = task.Id,
                    Title = task.Title,
                    Subject = task.Subject,
                    Deadline = task.Deadline,
                    Status = task.Status
                };

                return View(vm);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                await _schoolTaskServices.Delete(id);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(Guid id, SchoolTaskStatus status)
        {
            try
            {
                await _schoolTaskServices.ChangeStatus(id, status);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        private static SchoolTaskDto ToDto(SchoolTaskCreateUpdateViewModel vm)
        {
            return new SchoolTaskDto
            {
                Id = vm.Id,
                Title = vm.Title,
                Description = vm.Description,
                Subject = vm.Subject,
                Deadline = vm.Deadline,
                Status = vm.Status
            };
        }
    }
}