using AutoszereloFeketeAkosApi.Models;

namespace AutoszereloFeketeAkosApi.Repositories
{
    public interface IJobRepository
    {
        Task<List<Job>> GetJobsAsync();

        Task<Job> GetJobByIdAsync(Guid jobId);

        Task<Job> GetJobByClientNumAsync(Guid clientNum);

        void RegisterJob(Job newJob);

        void RemoveJob(Job workToRemove);

        Task SaveChangesAsync();
    }
}
