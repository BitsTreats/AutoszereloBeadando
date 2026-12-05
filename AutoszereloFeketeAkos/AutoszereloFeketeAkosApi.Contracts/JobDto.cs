using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class JobDto
    {
        public Guid Id { get; init; }

        public JobEnums.JOBCATEGORY JobCategory { get; init; }

        public JobEnums.JOBSTATE JobState { get; init; }

        public float JobTimeInHours { get; init; }
    }
}
