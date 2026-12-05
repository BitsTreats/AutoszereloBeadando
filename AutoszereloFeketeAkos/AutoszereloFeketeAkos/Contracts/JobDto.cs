using AutoszereloFeketeAkosApi.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class JobDto
    {
        public Guid Id { get; set; }

        public JobEnums.JOBCATEGORY JobCategory;

        public JobEnums.JOBSTATE JobState;

        public float JobTimeInHours { get; set; }
    }
}
