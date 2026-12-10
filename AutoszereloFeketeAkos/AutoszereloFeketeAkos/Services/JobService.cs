using AutoszereloFeketeAkosApi.Contracts;
using AutoszereloFeketeAkosApi.Models;
using AutoszereloFeketeAkosApi.Repositories;

namespace AutoszereloFeketeAkosApi.Services
{
    public class JobService : IJobSevice
    {
        private readonly IJobRepository _jobRepository;

        public JobService(IJobRepository jobRepository)
        {
            if (jobRepository is null)
            {
                throw new ArgumentNullException(nameof(jobRepository), "Repository cannot be null.");
            }

            _jobRepository = jobRepository;
        }

        public Task<List<Job>> GetJobsAsync()
        {
            return _jobRepository.GetJobsAsync();
        }

        public Task<Job> GetJobByIdAsync(Guid jobId)
        {
            if (jobId == Guid.Empty)
            {
                throw new ArgumentException("Job Id cannot be empty.", nameof(jobId));
            }

            return _jobRepository.GetJobByIdAsync(jobId);
        }

        public async Task RegisterNewJobAsync(Job newJob)
        {
            if (newJob is null)
            {
                throw new ArgumentNullException(nameof(newJob), "Job cannot be null.");
            }

            if (newJob.ShortDamageDesc is null || newJob.VehicleLicensePlate is null)
            {
                throw new ArgumentNullException(nameof(newJob), "Jobs ShortDamageDesc or VehicleLicensePlate cannot be null.");
            }
            else if (newJob.ShortDamageDesc == string.Empty || newJob.VehicleLicensePlate == string.Empty || newJob.ClientNum == Guid.Empty)
            {
                throw new ArgumentException("Jobs ShortDamageDesc or VehicleLicensePlate or ClientNum cannot be empty.", nameof(newJob));
            }

            _jobRepository.RegisterJob(newJob);
            await _jobRepository.SaveChangesAsync();
        }

        public async Task RemoveJobAsync(Guid jobId)
        {
            if (jobId == Guid.Empty)
            {
                throw new ArgumentException("Job Id cannot be empty.", nameof(jobId));
            }

            var jobToDel = await GetJobByIdAsync(jobId);

            if (jobToDel is null)
            {
                throw new NullReferenceException("No job was found.");
            }

            _jobRepository.RemoveJob(jobToDel);
            await _jobRepository.SaveChangesAsync();
        }

        public async Task UpdateJobAsync(Guid jobId, Job newJobData)
        {
            if (jobId == Guid.Empty)
            {
                throw new ArgumentException("Job Id cannot be empty.", nameof(jobId));
            }

            if (newJobData is null)
            {
                throw new ArgumentNullException(nameof(newJobData), "New jobs data cannot be null.");
            }

            if (newJobData.ShortDamageDesc is null || newJobData.VehicleLicensePlate is null)
            {
                throw new ArgumentNullException(nameof(newJobData), "Jobs ShortDamageDesc or VehicleLicensePlate cannot be null.");
            }
            else if (newJobData.ShortDamageDesc == string.Empty || newJobData.VehicleLicensePlate == string.Empty || newJobData.ClientNum == Guid.Empty)
            {
                throw new ArgumentException("Jobs ShortDamageDesc or VehicleLicensePlate or ClientNum cannot be empty.", nameof(newJobData));
            }

            var jobToUpdate = await GetJobByIdAsync(jobId);

            if (jobToUpdate is null)
            {
                throw new NullReferenceException("No update target was found.");
            }

            jobToUpdate.ClientNum = newJobData.ClientNum;
            jobToUpdate.VehicleLicensePlate = newJobData.VehicleLicensePlate;
            jobToUpdate.VehicleManufacturingYear = newJobData.VehicleManufacturingYear;
            jobToUpdate.JobCategory = newJobData.JobCategory;
            jobToUpdate.JobState = newJobData.JobState;
            jobToUpdate.JobLog = newJobData.JobLog;
            jobToUpdate.ShortDamageDesc = newJobData.ShortDamageDesc;
            jobToUpdate.DamageSeverity = newJobData.DamageSeverity;

            await _jobRepository.SaveChangesAsync();
        }
    }
}
