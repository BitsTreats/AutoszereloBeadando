using AutoszereloFeketeAkosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoszereloFeketeAkosApi.Repositories
{
    public class JobRepository : IJobRepository
    {
        private readonly AppDbContext _appDbContext;

        public JobRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<List<Job>> GetJobsAsync()
        {
            return await _appDbContext.JobList.AsNoTracking().ToListAsync();
        }

        public async Task<Job> GetJobByIdAsync(Guid clientNum)
        {
            return await _appDbContext.JobList
                .FirstOrDefaultAsync(job => job.ClientNum == clientNum);
        }

        public async Task<Job> GetJobByClientNumAsync(Guid jobId)
        {
            return await _appDbContext.JobList
                .FirstOrDefaultAsync(job => job.Id == jobId);
        }

        public void RegisterJob(Job newJob)
        {
            _appDbContext.JobList.Add(newJob);
        }

        public void RemoveJob(Job jobToRemove)
        {
            _appDbContext.JobList.Remove(jobToRemove);
        }

        public async Task SaveChangesAsync()
        {
            await _appDbContext.SaveChangesAsync();
        }
    }
}
