using AutoszereloFeketeAkosApi.Contracts;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoszereloFeketeAkosApi.Models
{
    public class Job
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Guid ClientNum { get; set; }
        [RegularExpression(@"[A-Z]{3}-[0-9]{3}")]
        public string VehicleLicensePlate { get; set; }
        [Range(1900, int.MaxValue)]
        public int VehicleManufacturingYear { get; set; }

        public JobHelper.JOBCATEGORY JobCategory { get; set; }

        public string ShortDamageDesc { get; set; }

        [Range(1, 10)]
        public int DamageSeverity { get; set; }

        public JobHelper.JOBSTATE JobState { get; set; }

        public string JobLog { get; set; }
    }
}
