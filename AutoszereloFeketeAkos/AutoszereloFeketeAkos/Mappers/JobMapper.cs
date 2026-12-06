using AutoszereloFeketeAkosApi.Contracts;
using AutoszereloFeketeAkosApi.Models;

namespace AutoszereloFeketeAkosApi.Mappers
{
    public static class JobMapper
    {
        public static Job ToJobtEntity(this AddJobRequest request) =>
            new()
            {
                ClientNum = request.ClientNum,
                VehicleLicensePlate = request.VehicleLicensePlate,
                VehicleManufacturingYear = request.VehicleManufacturingYear,
                JobCategory = request.JobCategory,
                JobState = request.JobState,
                DamageSeverity = request.DamageSeverity,
                ShortDamageDesc = request.ShortDamageDesc,
                JobLog = request.JobLog
            };

        public static Job ToJobtEntity(this UpdateJobRequest request) =>
            new()
            {
                ClientNum = request.ClientNum,
                VehicleLicensePlate = request.VehicleLicensePlate,
                VehicleManufacturingYear = request.VehicleManufacturingYear,
                JobCategory = request.JobCategory,
                JobState = request.JobState,
                DamageSeverity = request.DamageSeverity,
                ShortDamageDesc = request.ShortDamageDesc,
                JobLog = request.JobLog
            };

        public static JobDto ToDto(this Job entity) =>
            new()
            {
                ClientNum = entity.ClientNum,
                Id = entity.Id,
                JobCategory = entity.JobCategory,
                JobState = entity.JobState,
                DamageSeverity = entity.DamageSeverity,
                ShortDamageDesc = entity.ShortDamageDesc,
                JobLog = entity.JobLog,
                VehicleLicensePlate = entity.VehicleLicensePlate,
                VehicleManufacturingYear = entity.VehicleManufacturingYear
            };

        public static List<JobDto> ToDto(this List<Job> entity) =>
            entity
                .Select(job => job.ToDto())
                .ToList();
    }
}
