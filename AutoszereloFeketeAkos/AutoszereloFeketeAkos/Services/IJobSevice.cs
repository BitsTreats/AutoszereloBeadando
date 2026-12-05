using AutoszereloFeketeAkosApi.Models;

namespace AutoszereloFeketeAkosApi.Services
{
    public interface IJobSevice
    {
        Task<List<Job>> GetJobsAsync();

        Task<Job> GetJobByIdAsync(Guid jobId);

        Task RegisterNewJobAsync(Job newJob);

        Task UpdateJobAsync(Guid jobId, Job job);

        Task RemoveJobAsync(Guid jobId);
    }
}
