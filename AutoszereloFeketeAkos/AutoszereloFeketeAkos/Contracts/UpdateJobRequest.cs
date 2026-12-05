using AutoszereloFeketeAkosApi.Models;
using System.ComponentModel.DataAnnotations;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class UpdateJobRequest
    {
        public Guid ClientNum { get; set; }
        [RegularExpression("[A-Z]{3}-[0-9]{3}")]
        public string VehicleLicensePlate { get; set; }
        [Range(1900, int.MaxValue)]
        public int VehicleManufacturingYear { get; set; }

        public JobEnums.JOBCATEGORY JobCategory;

        public string ShortDamageDesc;

        [Range(1, 10)]
        public int DamageSeverity;

        public JobEnums.JOBSTATE JobState;

        public string JobLog;
    }
}
