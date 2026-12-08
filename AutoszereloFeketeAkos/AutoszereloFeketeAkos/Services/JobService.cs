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
            _jobRepository.RemoveJob(jobToDel);
            await _jobRepository.SaveChangesAsync();
        }

        public async Task UpdateJobAsync(Guid jobId, Job job)
        {
            if (jobId == Guid.Empty)
            {
                throw new ArgumentException("Job Id cannot be empty.", nameof(jobId));
            }

            if (job is null)
            {
                throw new ArgumentNullException(nameof(job), "New jobs data cannot be null.");
            }

            var jobToUpdate = await GetJobByIdAsync(jobId);
            jobToUpdate.ClientNum = job.ClientNum;
            jobToUpdate.VehicleLicensePlate = job.VehicleLicensePlate;
            jobToUpdate.VehicleManufacturingYear = job.VehicleManufacturingYear;
            jobToUpdate.JobCategory = job.JobCategory;
            jobToUpdate.JobState = job.JobState;
            jobToUpdate.JobLog = job.JobLog;
            jobToUpdate.ShortDamageDesc = job.ShortDamageDesc;
            jobToUpdate.DamageSeverity = job.DamageSeverity;

            await _jobRepository.SaveChangesAsync();
        }
    }
}
