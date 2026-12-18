using SchoolTaskManagerTAR25.Core.Domain;
using SchoolTaskManagerTAR25.Core.Dto;
using SchoolTaskManagerTAR25.Core.ServiceInterface;

namespace SchoolTaskManagerTAR25.Tests
{
    public class SchoolTaskTest : TestBase
    {
        private static SchoolTaskDto ValidDto(string subject = "Matemaatika", int daysAhead = 3)
        {
            return new SchoolTaskDto
            {
                Title = "Kodutöö",
                Description = "Lk 45",
                Subject = subject,
                Deadline = DateTime.Today.AddDays(daysAhead)
            };
        }

        [Fact]
        public async Task Should_CreateTask_WhenDataIsValid()
        {
            // Arrange
            SchoolTaskDto dto = ValidDto();

            // Act
            var result = await Svc<ISchoolTaskServices>().Create(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Kodutöö", result.Title);
            Assert.Equal("Matemaatika", result.Subject);
            Assert.Equal(SchoolTaskStatus.ToDo, result.Status);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Should_ThrowArgumentException_WhenTitleIsEmpty(string? title)
        {
            // Arrange
            SchoolTaskDto dto = ValidDto();
            dto.Title = title;

            // Act ja Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => Svc<ISchoolTaskServices>().Create(dto));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public async Task Should_ThrowArgumentException_WhenSubjectIsEmpty(string? subject)
        {
            // Arrange
            SchoolTaskDto dto = ValidDto();
            dto.Subject = subject;

            // Act ja Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => Svc<ISchoolTaskServices>().Create(dto));
        }

        [Fact]
        public async Task Should_ThrowArgumentException_WhenDeadlineIsInPast()
        {
            // Arrange
            SchoolTaskDto dto = ValidDto(daysAhead: -1);

            // Act ja Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => Svc<ISchoolTaskServices>().Create(dto));
        }

        [Fact]
        public async Task Should_ChangeStatus_WhenTaskExists()
        {
            // Arrange
            var svc = Svc<ISchoolTaskServices>();
            var created = await svc.Create(ValidDto());

            // Act
            var result = await svc.ChangeStatus(
                created.Id!.Value,
                SchoolTaskStatus.Done);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(SchoolTaskStatus.Done, result.Status);
        }

        [Fact]
        public async Task Should_ThrowKeyNotFound_WhenTaskDoesNotExist()
        {
            // Arrange
            Guid wrongGuid = Guid.NewGuid();

            // Act ja Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => Svc<ISchoolTaskServices>().DetailAsync(wrongGuid));
        }

        [Fact]
        public async Task Should_ReturnOnlyUpcomingNotDoneTasks_WhenGetUpcoming()
        {
            // Arrange
            var svc = Svc<ISchoolTaskServices>();

            await svc.Create(ValidDto(daysAhead: 2));
            await svc.Create(ValidDto(daysAhead: 30));

            var done = await svc.Create(ValidDto(daysAhead: 1));
            await svc.ChangeStatus(done.Id!.Value, SchoolTaskStatus.Done);

            // Act
            var result = await svc.GetUpcoming(7);

            // Assert
            Assert.Single(result);
            Assert.Equal(DateTime.Today.AddDays(2), result[0].Deadline);
        }

        [Fact]
        public async Task Should_FilterBySubject_WhenGetBySubject()
        {
            // Arrange
            var svc = Svc<ISchoolTaskServices>();

            await svc.Create(ValidDto("Matemaatika"));
            await svc.Create(ValidDto("Eesti keel"));

            // Act
            var result = await svc.GetBySubject("Eesti keel");

            // Assert
            Assert.Single(result);
            Assert.Equal("Eesti keel", result[0].Subject);
        }

        [Fact]
        public async Task Should_RemoveTask_WhenDelete()
        {
            // Arrange
            var svc = Svc<ISchoolTaskServices>();
            var created = await svc.Create(ValidDto());

            // Act
            var delete = await svc.Delete(created.Id!.Value);
            var result = await svc.GetAll();

            // Assert
            Assert.NotNull(delete);
            Assert.Equal(created.Id, delete.Id);
            Assert.Empty(result);
        }
    }
}