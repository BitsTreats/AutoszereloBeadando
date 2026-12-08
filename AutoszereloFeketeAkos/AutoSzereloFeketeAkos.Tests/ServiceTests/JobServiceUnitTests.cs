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

        [Fact]
        public async Task DbHasJobs_GetJobsAsync_ReturnsJobsList()
        {
            // Arrange
            List<Job> existingJobsList = new List<Job>();
            existingJobsList.Add(new Job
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
            });
            existingJobsList.Add(new Job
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
            });

            _mockedJobRepository.GetJobsAsync().Returns(existingJobsList);

            // Act
            var recievedJobsList = await _jobService.GetJobsAsync();

            // Assert
            await _mockedJobRepository.Received().GetJobsAsync();
            Assert.NotEmpty(recievedJobsList);
        }

        [Fact]
        public async Task DbHasNoJobs_GetJobsAsync_ReturnsEmptyJobsList()
        {
            // Arrange
            List<Job> jobsList = new List<Job>();

            _mockedJobRepository.GetJobsAsync().Returns(jobsList);

            // Act
            var recievedJobsList = await _jobService.GetJobsAsync();

            // Assert
            await _mockedJobRepository.Received().GetJobsAsync();
            Assert.Empty(recievedJobsList);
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

        [Fact]
        public async Task InValidJobId_GetJobByIdAsync_ReturnsJob()
        {
            // Arrange
            var invalidJobId = Guid.CreateVersion7();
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
                () => _jobService.GetJobByIdAsync(invalidJobId));

            // Assert
            await _mockedJobRepository.Received().GetJobByIdAsync(invalidJobId);

            Assert.Null(caughtException);
        }

        [Fact]
        public async Task NoJobId_GetJobByIdAsync_ThrowsArgumentException()
        {
            // Arrange
            var jobId = Guid.Empty;

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.GetJobByIdAsync(jobId));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("jobId", exception.ParamName);
            Assert.StartsWith("Job Id cannot be empty.", exception.Message);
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

        [Fact]
        public async Task JobWithNoLicencePlateData_RegisterNewJobAsync_ThrowsArgumentException()
        {
            // Arrange
            var job = new Job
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
            };

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.RegisterNewJobAsync(job));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("newJob", exception.ParamName);
            Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate cannot be empty.", exception.Message);
        }

        [Fact]
        public async Task JobWithNullLicencePlateData_RegisterNewJobAsync_ThrowsArgumentNullException()
        {
            // Arrange
            var job = new Job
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
            };

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.RegisterNewJobAsync(job));

            // Assert
            var exception = Assert.IsType<ArgumentNullException>(caughtException);
            Assert.Equal("newJob", exception.ParamName);
            Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate cannot be null.", exception.Message);
        }

        [Fact]
        public async Task JobWithNoShortDamageDescData_RegisterNewJobAsync_ThrowsArgumentException()
        {
            // Arrange
            var job = new Job
            {
                Id = Guid.CreateVersion7(),
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "UIO-765",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = string.Empty,
                JobLog = ""
            };

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.RegisterNewJobAsync(job));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("newJob", exception.ParamName);
            Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate cannot be empty.", exception.Message);
        }

        [Fact]
        public async Task JobWithNullShortDamageDescData_RegisterNewJobAsync_ThrowsArgumentNullException()
        {
            // Arrange
            var job = new Job
            {
                Id = Guid.CreateVersion7(),
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "GHF-554",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = null,
                JobLog = ""
            };

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.RegisterNewJobAsync(job));

            // Assert
            var exception = Assert.IsType<ArgumentNullException>(caughtException);
            Assert.Equal("newJob", exception.ParamName);
            Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate cannot be null.", exception.Message);
        }

        [Fact]
        public async Task Null_RegisterNewJobAsync_ThrowsArgumentNullException()
        {
            // Arrange


            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.RegisterNewJobAsync(null));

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

        [Fact]
        public async Task InValidJobIdAndValidJobData_UpdateJobAsync_UpdatesTheJob()
        {
            // Arrange
            var jobToUpdateId = Guid.CreateVersion7();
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

            _mockedJobRepository.GetJobByIdAsync(jobToUpdate.Id).Returns(jobToUpdate);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.UpdateJobAsync(jobToUpdateId, newJobData));

            // Assert
            var exception = Assert.IsType<NullReferenceException>(caughtException);
            await _mockedJobRepository.Received().GetJobByIdAsync(jobToUpdateId);
            await _mockedJobRepository.DidNotReceive().SaveChangesAsync();
            Assert.StartsWith("No update target was found.", exception.Message);
        }

        [Fact]
        public async Task NoJobIdAndValidJobData_UpdateJobAsync_ThrowsArgumentException()
        {
            // Arrange
            var jobToUpdateId = Guid.Empty;
            var newJobData = new Job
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

            _mockedJobRepository.GetJobByIdAsync(newJobData.Id).Returns(newJobData);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.UpdateJobAsync(jobToUpdateId, newJobData));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("jobId", exception.ParamName);
            Assert.StartsWith("Job Id cannot be empty.", exception.Message);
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

        [Fact]
        public async Task ValidJobIdAndNullLicencePlate_UpdateJobAsync_ThrowsArgumentException()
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

            var newJobData = new Job
            {
                Id = jobToUpdateId,
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = null,
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body was slightly damaged.",
                JobLog = ""
            };

            _mockedJobRepository.GetJobByIdAsync(jobToUpdateId).Returns(jobToUpdate);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.UpdateJobAsync(jobToUpdateId, newJobData));

            // Assert
            var exception = Assert.IsType<ArgumentNullException>(caughtException);
            Assert.Equal("newJobData", exception.ParamName);
            Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate cannot be null.", exception.Message);
        }

        [Fact]
        public async Task ValidJobIdAndNoLicencePlate_UpdateJobAsync_ThrowsArgumentException()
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

            var newJobData = new Job
            {
                Id = jobToUpdateId,
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = string.Empty,
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = "Body was slightly damaged.",
                JobLog = ""
            };

            _mockedJobRepository.GetJobByIdAsync(jobToUpdateId).Returns(jobToUpdate);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.UpdateJobAsync(jobToUpdateId, newJobData));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("newJobData", exception.ParamName);
            Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate or ClientNum cannot be empty.", exception.Message);
        }

        [Fact]
        public async Task ValidJobIdAndNullShortDamageDesc_UpdateJobAsync_ThrowsArgumentException()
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

            var newJobData = new Job
            {
                Id = jobToUpdateId,
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "GHF-554",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = null,
                JobLog = ""
            };

            _mockedJobRepository.GetJobByIdAsync(jobToUpdateId).Returns(jobToUpdate);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.UpdateJobAsync(jobToUpdateId, newJobData));

            // Assert
            var exception = Assert.IsType<ArgumentNullException>(caughtException);
            Assert.Equal("newJobData", exception.ParamName);
            Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate cannot be null.", exception.Message);
        }

        [Fact]
        public async Task ValidJobIdAndNoShortDamageDesc_UpdateJobAsync_ThrowsArgumentException()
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

            var newJobData = new Job
            {
                Id = jobToUpdateId,
                ClientNum = Guid.CreateVersion7(),
                VehicleLicensePlate = "GHF-554",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = string.Empty,
                JobLog = ""
            };

            _mockedJobRepository.GetJobByIdAsync(jobToUpdateId).Returns(jobToUpdate);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.UpdateJobAsync(jobToUpdateId, newJobData));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("newJobData", exception.ParamName);
            Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate or ClientNum cannot be empty.", exception.Message);
        }

        [Fact]
        public async Task ValidJobIdAndNoClientNum_UpdateJobAsync_ThrowsArgumentException()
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

            var newJobData = new Job
            {
                Id = jobToUpdateId,
                ClientNum = Guid.Empty,
                VehicleLicensePlate = "GHF-554",
                VehicleManufacturingYear = 1990,
                DamageSeverity = 5,
                JobCategory = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBCATEGORY.BODY,
                JobState = AutoszereloFeketeAkosApi.Contracts.JobHelper.JOBSTATE.PREPARING,
                ShortDamageDesc = string.Empty,
                JobLog = ""
            };

            _mockedJobRepository.GetJobByIdAsync(jobToUpdateId).Returns(jobToUpdate);

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.UpdateJobAsync(jobToUpdateId, newJobData));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("newJobData", exception.ParamName);
            Assert.StartsWith("Jobs ShortDamageDesc or VehicleLicensePlate or ClientNum cannot be empty.", exception.Message);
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

        [Fact]
        public async Task InValidJobId_RemoveJobAsync_ThrowsNullReferenceException()
        {
            // Arrange
            var jobToDeleteId = Guid.CreateVersion7();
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
                () => _jobService.RemoveJobAsync(jobToDeleteId));

            // Assert
            var exception = Assert.IsType<NullReferenceException>(caughtException);
            await _mockedJobRepository.Received().GetJobByIdAsync(jobToDeleteId);
            _mockedJobRepository.DidNotReceive().RemoveJob(jobToDelete);
            await _mockedJobRepository.DidNotReceive().SaveChangesAsync();
            Assert.StartsWith("No job was found.", exception.Message);
        }

        [Fact]
        public async Task NoJobId_RemoveJobAsync_DeletesJob()
        {
            // Arrange
            var jobToDeleteId = Guid.Empty;

            // Act
            var caughtException = await Record.ExceptionAsync(
                () => _jobService.RemoveJobAsync(jobToDeleteId));

            // Assert
            var exception = Assert.IsType<ArgumentException>(caughtException);
            Assert.Equal("jobId", exception.ParamName);
            Assert.StartsWith("Job Id cannot be empty.", exception.Message);
        }
    }
}
