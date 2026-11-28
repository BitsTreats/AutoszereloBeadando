using AutoszereloFeketeAkosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoszereloFeketeAkosApi.Repositories
{
    public class WorkRepository : IWorkRepository
    {
        private readonly AppDbContext _appDbContext;

        public WorkRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<List<Work>> GetOngoingWorkListAsync()
        {
            return await _appDbContext.WorkList.AsNoTracking().ToListAsync();
        }

        public async Task<Work> GetWorkByClientNumAsync(int clientNum)
        {
            return await _appDbContext.WorkList
                .FirstOrDefaultAsync(work => work.ClientNum == clientNum);
        }

        public async Task<Work> GetWorkByIdAsync(int workId)
        {
            return await _appDbContext.WorkList
                .FirstOrDefaultAsync(work => work.Id == workId);
        }

        public void RegisterWork(Work newWork)
        {
            _appDbContext.WorkList.Add(newWork);
        }

        public void RemoveWork(Work workToRemove)
        {
            _appDbContext.WorkList.Remove(workToRemove);
        }

        public async Task SaveChangesAsync()
        {
            await _appDbContext.SaveChangesAsync();
        }
    }
}
