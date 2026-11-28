using AutoszereloFeketeAkosApi.Models;

namespace AutoszereloFeketeAkosApi.Repositories
{
    public interface IWorkRepository
    {
        Task<List<Work>> GetOngoingWorkListAsync();

        Task<Work> GetWorkByIdAsync(int workId);

        Task<Work> GetWorkByClientNumAsync(int clientNum);

        void RegisterWork(Work newWork);

        void RemoveWork(Work workToRemove);

        Task SaveChangesAsync();
    }
}
