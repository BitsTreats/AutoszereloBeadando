using System.ComponentModel.DataAnnotations;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class AddJobRequest
    {
        [Required]
        public Guid ClientNum { get; init; }
        
        [Required]
        [RegularExpression("[A-Z]{3}-[0-9]{3}")]
        public string VehicleLicensePlate { get; init; }

        [Required]
        [Range(1900, int.MaxValue)]
        public int VehicleManufacturingYear { get; init; }

        [Required]
        public JobHelper.JOBCATEGORY JobCategory { get; init; }

        [Required]
        public string ShortDamageDesc { get; init; }

        [Required]
        [Range(1, 10)]
        public int DamageSeverity { get; init; }

        [Required]
        public JobHelper.JOBSTATE JobState { get; init; }

        [Required]
        public string JobLog { get; init; }
    }
}
