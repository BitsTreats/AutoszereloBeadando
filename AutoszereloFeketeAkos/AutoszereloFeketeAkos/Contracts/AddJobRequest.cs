using AutoszereloFeketeAkosApi.Models;
using System.ComponentModel.DataAnnotations;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class AddJobRequest
    {
        [Required]
        public Guid ClientNum { get; set; }

        [Required]
        [RegularExpression("[A-Z]{3}-[0-9]{3}")]
        public string VehicleLicensePlate { get; set; }

        [Required]
        [Range(1900, int.MaxValue)]
        public int VehicleManufacturingYear { get; set; }

        [Required]
        public JobEnums.JOBCATEGORY JobCategory;

        public string ShortDamageDesc;

        [Required]
        [Range(1, 10)]
        public int DamageSeverity;

        [Required]
        public JobEnums.JOBSTATE JobState;

        public string JobLog;
    }
}
