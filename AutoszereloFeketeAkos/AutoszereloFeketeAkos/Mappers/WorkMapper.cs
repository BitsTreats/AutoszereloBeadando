using AutoszereloFeketeAkosApi.Contracts;
using AutoszereloFeketeAkosApi.Models;

namespace AutoszereloFeketeAkosApi.Mappers
{
    public static class WorkMapper
    {
        public static Work ToWorktEntity(this AddWorkRequest request) =>
            new()
            {
                ClientNum = request.ClientNum,
                VehicleLicensePlate = request.VehicleLicensePlate,
                VehicleManufacturingYear = request.VehicleManufacturingYear,
                WorkCategory = request.WorkCategory,
                WorkState = request.WorkState,
                DamageSeverity = request.DamageSeverity,
                ShortDamageDesc = request.ShortDamageDesc,
                WorkLog = request.WorkLog
            };

        public static Work ToWorktEntity(this UpdateWorkRequest request) =>
            new()
            {
                ClientNum = request.ClientNum,
                VehicleLicensePlate = request.VehicleLicensePlate,
                VehicleManufacturingYear = request.VehicleManufacturingYear,
                WorkCategory = request.WorkCategory,
                WorkState = request.WorkState,
                DamageSeverity = request.DamageSeverity,
                ShortDamageDesc = request.ShortDamageDesc,
                WorkLog = request.WorkLog
            };

        public static WorkDto ToDto(this Work entity) =>
            new()
            {
                Id = entity.Id,
                WorkCategory = entity.WorkCategory,
                WorkState = entity.WorkState,
                WorkTimeInHours = 0
            };

        public static List<WorkDto> ToDto(this List<Work> entity) =>
            entity
                .Select(work => work.ToDto())
                .ToList();
    }
}
