using AutoszereloFeketeAkosApi.Models;
using AutoszereloFeketeAkosApi.Repositories;
using AutoszereloFeketeAkosApi.Services;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoSzereloFeketeAkos.Tests.ServiceTests
{
    public class JobServiceUnitTests
    {
        private readonly IJobRepository _mockedJobRepository;

        private readonly IClientRepository _mockedClientRepository;

        private readonly JobService _jobService;

        private readonly ClientService _clientService;

        public JobServiceUnitTests()
        {
            _mockedJobRepository = Substitute.For<IJobRepository>();
            _jobService = new JobService(_mockedJobRepository);
            _mockedClientRepository = Substitute.For<IClientRepository>();
            _clientService = new ClientService(_mockedClientRepository);
        }

        [Theory]
        [MemberData(nameof(EmptyAndNotEmptyJobList))]
        public async Task DbWithAndWithoutJobs_GetJobsAsync_ReturnsJobsList(List<Job> jobsList)
        {
            // Arrange
            _mockedJobRepository.GetJobsAsync().Returns(jobsList);

            // Act
            var recievedJobsList = await _jobService.GetJobsAsync();

            // Assert
            if (jobsList.Count < 1)
            {
                await _mockedJobRepository.Received().GetJobsAsync();
                Assert.Empty(recievedJobsList);
            }
            else
            {
                await _mockedJobRepository.Received().GetJobsAsync();
                Assert.NotEmpty(recievedJobsList);
            }
        }

        [Fact]
        public async Task ValidJobId_GetJobByIdAsync_ReturnsJob()
        {
            // Arrange
            var job = new Job
            {
                Id = Guid.CreateVersion7(),
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "BNA-561",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body damage.",
                JobLog = ""
            };

            _mockedJobRepository.GetJobByIdAsync(job.Id).Returns(job);

            // Act
            var returnedJob = await _jobService.GetJobByIdAsync(job.Id);

            // Assert
            await _mockedJobRepository.Received().GetJobByIdAsync(returnedJob.Id);
            Assert.True(returnedJob == job);
        }

        [Theory]
        [MemberData(nameof(EmptyOrInValidJobId))]
        public async Task InValidJobId_GetJobByIdAsync_ReturnsJob(Guid jobId)
        {
            // Arrange
            var job = new Job
            {
                Id = Guid.CreateVersion7(),
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "BNA-561",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body damage.",
                JobLog = ""
            };

            _mockedJobRepository.GetJobByIdAsync(job.Id).Returns(job);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.GetJobByIdAsync(jobId));

            // Assert
            if(jobId != Guid.Empty)
            {
                await _mockedJobRepository.Received().GetJobByIdAsync(jobId);
                Assert.Null(caughtException);
            }
            else
            {
                var exception = Assert.IsType<ArgumentException>(caughtException);
                Assert.Equal("jobId", exception.ParamName);
                Assert.StartsWith("Job Id cannot be empty.", exception.Message);
            }
        }

        [Fact]
        public async Task ValidJobWithAllData_RegisterNewJobAsync_AddsNewJob()
        {
            // Arrange
            var job = new Job
            {
                Id = Guid.CreateVersion7(),
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "BNA-561",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body damage.",
                JobLog = ""
            };

            // Act
            await _jobService.RegisterNewJobAsync(job);

            // Assert
            _mockedJobRepository.Received().RegisterJob(job);
            await _mockedJobRepository.Received().SaveChangesAsync();
        }

        [Theory]
        [MemberData(nameof(InvalidJobVariations))]
        public async Task JobWithInvalidData_RegisterNewJobAsync_ThrowsArgumentExceptionOrArgumentNullException(Job job)
        {
            // Arrange

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.RegisterNewJobAsync(job));

            // Assert
            if (job.VehicleLicensePlate is null || job.ShortDamageDesc is null)
            {
                var exception = Assert.IsType<ArgumentNullException>(caughtException);
                Assert.Equal("newJob", exception.ParamName);
                Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate cannot be null.", exception.Message);
            }
            else if (job.ShortDamageDesc == string.Empty || job.VehicleLicensePlate == string.Empty || job.ClientNum == Guid.Empty)
            {
                var exception = Assert.IsType<ArgumentException>(caughtException);
                Assert.Equal("newJob", exception.ParamName);
                Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate or ClientNum cannot be empty.", exception.Message);
            }
        }

        [Theory]
        [InlineData(null)]
        public async Task Null_RegisterNewJobAsync_ThrowsArgumentNullException(Job job)
        {
            // Arrange


            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.RegisterNewJobAsync(job));

            // Assert
            var exception = Assert.IsType<ArgumentNullException>(caughtException);
            Assert.Equal("newJob", exception.ParamName);
            Assert.StartsWith("Job cannot be null.", exception.Message);
        }

        [Fact]
        public async Task ValidJobIdAndValidJobData_UpdateJobAsync_UpdatesTheJob()
        {
            // Arrange
            var jobToUpdateId = Guid.CreateVersion7();
            var jobToUpdateClientId = Guid.CreateVersion7();
            var jobToUpdate = new Job
            {
                Id = jobToUpdateId,
                ClientNum = jobToUpdateClientId,
                VehicleLicensePlate = "GHF-554",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body was slightly damaged.",
                JobLog = ""
            };

            var newJobData = new Job
            {
                Id = jobToUpdateId,
                ClientNum = jobToUpdateClientId,
                VehicleLicensePlate = "HFG-545",
                VehicleManufacturingYear = 2000,
                DamageSeverity = 3,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.INPROGRESS,
                ShortDamageDesc = "Body was less damaged then expected.",
                JobLog = "Checked out the whole car, didn't find anything to hard to repair."
            };

            _mockedJobRepository.GetJobByIdAsync(jobToUpdateId).Returns(jobToUpdate);

            // Act
            await _jobService.UpdateJobAsync(jobToUpdateId, newJobData);

            // Assert
            await _mockedJobRepository.Received().GetJobByIdAsync(jobToUpdateId);
            await _mockedJobRepository.Received().SaveChangesAsync();

            var updatedJob = await _mockedJobRepository.GetJobByIdAsync(jobToUpdateId);

            Assert.Equal(newJobData.ClientNum, updatedJob.ClientNum);
            Assert.Equal(newJobData.DamageSeverity, updatedJob.DamageSeverity);
            Assert.Equal(newJobData.ShortDamageDesc, updatedJob.ShortDamageDesc);
            Assert.Equal(newJobData.Id, updatedJob.Id);
            Assert.Equal(newJobData.JobCategory, updatedJob.JobCategory);
            Assert.Equal(newJobData.JobState, updatedJob.JobState);
            Assert.Equal(newJobData.JobLog, updatedJob.JobLog);
            Assert.Equal(newJobData.VehicleLicensePlate, updatedJob.VehicleLicensePlate);
            Assert.Equal(newJobData.VehicleManufacturingYear, updatedJob.VehicleManufacturingYear);
        }

        [Theory]
        [MemberData(nameof(EmptyOrInValidJobId))]
        public async Task InValidOrEmptyJobIdAndValidJobData_UpdateJobAsync_ThrowsNullReferenceExceptionOrArgumentException(Guid jobId)
        {
            // Arrange
            var jobToUpdateClientId = Guid.CreateVersion7();
            var jobToUpdate = new Job
            {
                Id = Guid.CreateVersion7(),
                ClientNum = jobToUpdateClientId,
                VehicleLicensePlate = "GHF-554",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body was slightly damaged.",
                JobLog = ""
            };

            var newJobData = new Job
            {
                Id = jobId,
                ClientNum = jobToUpdateClientId,
                VehicleLicensePlate = "HFG-545",
                VehicleManufacturingYear = 2000,
                DamageSeverity = 3,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.INPROGRESS,
                ShortDamageDesc = "Body was less damaged then expected.",
                JobLog = "Checked out the whole car, didn't find anything to hard to repair."
            };

            _mockedJobRepository.GetJobByIdAsync(jobToUpdate.Id).Returns(jobToUpdate);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.UpdateJobAsync(jobId, newJobData));

            // Assert
            if (jobId != Guid.Empty)
            {
                var exception = Assert.IsType<NullReferenceException>(caughtException);
                await _mockedJobRepository.Received().GetJobByIdAsync(jobId);
                await _mockedJobRepository.DidNotReceive().SaveChangesAsync();
                Assert.StartsWith("No update target was found.", exception.Message);
            }
            else
            {
                var exception = Assert.IsType<ArgumentException>(caughtException);
                Assert.Equal("jobId", exception.ParamName);
                Assert.StartsWith("Job Id cannot be empty.", exception.Message);
            }
        }

        [Fact]
        public async Task ValidJobIdAndNoJobData_UpdateJobAsync_ThrowsArgumentException()
        {
            // Arrange
            var jobToUpdateId = Guid.CreateVersion7();
            var jobToUpdate = new Job
            {
                Id = jobToUpdateId,
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "GHF-554",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body was slightly damaged.",
                JobLog = ""
            };

            var newJobData = new Job();

            _mockedJobRepository.GetJobByIdAsync(jobToUpdateId).Returns(jobToUpdate);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.UpdateJobAsync(jobToUpdateId, newJobData));

            // Assert
            var exception = Assert.IsType<ArgumentNullException>(caughtException);
            Assert.Equal("newJobData", exception.ParamName);
            Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate cannot be null.", exception.Message);
        }

        [Theory]
        [MemberData(nameof(InvalidJobVariations))]
        public async Task ValidJobIdAndJobDataVatiants_UpdateJobAsync_ThrowsArgumentException(Job job)
        {
            // Arrange
            Guid validJobId = Guid.CreateVersion7();

            var jobToUpdate = new Job
            {
                Id = validJobId,
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "GHF-554",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body was slightly damaged.",
                JobLog = ""
            };

            _mockedJobRepository.GetJobByIdAsync(validJobId).Returns(jobToUpdate);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.UpdateJobAsync(validJobId, job));

            // Assert
            if (job.ShortDamageDesc is null || job.VehicleLicensePlate is null)
            {
                var exception = Assert.IsType<ArgumentNullException>(caughtException);
                Assert.Equal("newJobData", exception.ParamName);
                Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate cannot be null.", exception.Message);
            }
            else if (job.ShortDamageDesc == string.Empty || job.VehicleLicensePlate == string.Empty || job.ClientNum == Guid.Empty)
            {
                var exception = Assert.IsType<ArgumentException>(caughtException);
                Assert.Equal("newJobData", exception.ParamName);
                Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate or ClientNum cannot be empty.", exception.Message);
            }
        }

        [Fact]
        public async Task ValidJobId_RemoveJobAsync_DeletesJob()
        {
            // Arrange
            var jobToDeleteId = Guid.CreateVersion7();
            var jobToDelete = new Job
            {
                Id = jobToDeleteId,
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "GHF-554",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body was slightly damaged.",
                JobLog = ""
            };

            _mockedJobRepository.GetJobByIdAsync(jobToDeleteId).Returns(jobToDelete);

            // Act
            await _jobService.RemoveJobAsync(jobToDeleteId);

            // Assert
            await _mockedJobRepository.Received().GetJobByIdAsync(jobToDeleteId);
            await _mockedJobRepository.Received().SaveChangesAsync();
        }

        [Theory]
        [MemberData(nameof(EmptyOrInValidJobId))]
        public async Task EmptyOrInValidJobId_RemoveJobAsync_ThrowsNullReferenceExceptionOrArgumentException(Guid jobId)
        {
            // Arrange
            var jobToDelete = new Job
            {
                Id = Guid.CreateVersion7(),
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "GHF-554",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body was slightly damaged.",
                JobLog = ""
            };

            _mockedJobRepository.GetJobByIdAsync(jobToDelete.Id).Returns(jobToDelete);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.RemoveJobAsync(jobId));

            // Assert
            if (jobId != Guid.Empty)
            {
                var exception = Assert.IsType<NullReferenceException>(caughtException);
                await _mockedJobRepository.Received().GetJobByIdAsync(jobId);
                _mockedJobRepository.DidNotReceive().RemoveJob(jobToDelete);
                await _mockedJobRepository.DidNotReceive().SaveChangesAsync();
                Assert.StartsWith("No job was found.", exception.Message);
            }
            else
            {
                var exception = Assert.IsType<ArgumentException>(caughtException);
                Assert.Equal("jobId", exception.ParamName);
                Assert.StartsWith("Job Id cannot be empty.", exception.Message);
            }
        }

        public static IEnumerable<object[]> EmptyOrInValidJobId =>
        new List<object[]>
        {
                    new object[] { Guid.Empty},
                    new object[] { Guid.CreateVersion7() }
        };

        public static IEnumerable<object[]> EmptyAndNotEmptyJobList =>
            new List<object[]>
            {
                new object[] {new List<Job>()},
                new object[] { new List<Job>() {
                    new Job
                    {
                        Id = Guid.CreateVersion7(),
                        ClientNum = Guid.CreateVersion7(),
                        VehicleLicensePlate = "UIQ-278",
                        VehicleManufacturingYear = 2001,
                        DamageSeverity = 3,
                        JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.ENGINE,
                        JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.INPROGRESS,
                        ShortDamageDesc = "Engine damage.",
                        JobLog = ""
                    },
                    new Job
                    {
                        Id = Guid.CreateVersion7(),
                        ClientNum = Guid.CreateVersion7(),
                        VehicleLicensePlate = "BNA-561",
                        VehicleManufacturingYear = 1990,
                        DamageSeverity = 5,
                        JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                        JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                        ShortDamageDesc = "Body damage.",
                        JobLog = ""
                    }
                } }
            };

        public static IEnumerable<object[]> InvalidJobVariations =>
            new List<object[]>
            {
                new object[] { new Job
                {
                    Id = Guid.CreateVersion7(),
                    ClientNum = Guid.CreateVersion7(),
                    VehicleLicensePlate = string.Empty,
                    VehicleManufacturingYear = 1990,
                    DamageSeverity = 5,
                    JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                    JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                    ShortDamageDesc = "Body damage.",
                    JobLog = ""
                } },

                new object[]{ new Job
                {
                    Id = Guid.CreateVersion7(),
                    ClientNum = Guid.CreateVersion7(),
                    VehicleLicensePlate = null,
                    VehicleManufacturingYear = 1990,
                    DamageSeverity = 5,
                    JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                    JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                    ShortDamageDesc = "Body damage.",
                    JobLog = ""
                } },

                new object[] { new Job
                {
                    Id = Guid.CreateVersion7(),
                    ClientNum = Guid.CreateVersion7(),
                    VehicleLicensePlate = "JKL-876",
                    VehicleManufacturingYear = 1990,
                    DamageSeverity = 5,
                    JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                    JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                    ShortDamageDesc = string.Empty,
                    JobLog = ""
                } },

                new object[]{ new Job
                {
                    Id = Guid.CreateVersion7(),
                    ClientNum = Guid.CreateVersion7(),
                    VehicleLicensePlate = "JKL-876",
                    VehicleManufacturingYear = 1990,
                    DamageSeverity = 5,
                    JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                    JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                    ShortDamageDesc = null,
                    JobLog = ""
                } },

                new object[]{ new Job
                {
                    Id = Guid.CreateVersion7(),
                    ClientNum = Guid.Empty,
                    VehicleLicensePlate = "JKL-876",
                    VehicleManufacturingYear = 1990,
                    DamageSeverity = 5,
                    JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                    JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                    ShortDamageDesc = "Slight damage",
                    JobLog = ""
                } },
            };
    }
}
