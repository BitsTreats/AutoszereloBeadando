using AutoszereloFeketeAkosApi.Models;
using AutoszereloFeketeAkosApi.Repositories;

namespace AutoszereloFeketeAkosApi.Services
{
    public class WorkService : IWorkSevice
    {
        private readonly IWorkRepository _workRepository;

        public WorkService(IWorkRepository workRepository)
        {
            if (workRepository is null)
            {
                throw new ArgumentNullException(nameof(workRepository));
            }

            _workRepository = workRepository;
        }

        public Task<List<Work>> GetOngoingWorkListAsync()
        {
            return _workRepository.GetOngoingWorkListAsync();
        }

        public Task<Work> GetWorkByIdAsync(int workId)
        {
            return _workRepository.GetWorkByIdAsync(workId);
        }

        public async Task RegisterNewWorkAsync(Work newWork)
        {
            if (newWork is null)
            {
                throw new ArgumentNullException(nameof(newWork));
            }

            _workRepository.RegisterWork(newWork);
            await _workRepository.SaveChangesAsync();
        }

        public async Task RemoveWorkAsync(int workId)
        {
            var workToDel = await GetWorkByIdAsync(workId);
            _workRepository.RemoveWork(workToDel);
            await _workRepository.SaveChangesAsync();
        }

        public async Task UpdateWorkAsync(int workId, Work work)
        {
            if (work is null)
            {
                throw new ArgumentNullException(nameof(work));
            }

            var workToUpdate = await GetWorkByIdAsync(workId);
            workToUpdate.ClientNum = work.ClientNum;
            workToUpdate.VehicleLicensePlate = work.VehicleLicensePlate;
            workToUpdate.VehicleManufacturingYear = work.VehicleManufacturingYear;
            workToUpdate.WorkCategory = work.WorkCategory;
            workToUpdate.WorkState = work.WorkState;
            workToUpdate.WorkLog = work.WorkLog;
            workToUpdate.ShortDamageDesc = work.ShortDamageDesc;
            workToUpdate.DamageSeverity = work.DamageSeverity;

            await _workRepository.SaveChangesAsync();
        }
    }
}
