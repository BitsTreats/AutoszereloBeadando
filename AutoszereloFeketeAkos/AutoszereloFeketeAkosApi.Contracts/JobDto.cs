using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class JobDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; init; }
        public Guid ClientNum { get; init; }
        [RegularExpression(@"[A-Z]{3}-[0-9]{3}")]
        public string VehicleLicensePlate { get; init; }
        [Range(1900, int.MaxValue)]
        public int VehicleManufacturingYear { get; init; }

        public JobHelper.JOBCATEGORY JobCategory { get; init; }

        public string ShortDamageDesc { get; init; }

        [Range(1, 10)]
        public int DamageSeverity { get; init; }

        public JobHelper.JOBSTATE JobState { get; init; }

        public string JobLog { get; init; }
    }
}
