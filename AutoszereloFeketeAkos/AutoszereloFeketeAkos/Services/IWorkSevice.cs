using AutoszereloFeketeAkosApi.Models;

namespace AutoszereloFeketeAkosApi.Services
{
    public interface IWorkSevice
    {
        Task<List<Work>> GetOngoingWorkListAsync();

        Task<Work> GetWorkByIdAsync(int workId);

        Task RegisterNewWorkAsync(Work newWork);

        Task UpdateWorkAsync(int workId, Work work);

        Task RemoveWorkAsync(int workId);
    }
}
