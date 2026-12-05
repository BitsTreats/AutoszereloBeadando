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
        [RegularExpression("[A-Z]{3}-[0-9]{3}")]
        public string VehicleLicensePlate { get; set; }
        [Range(1900, int.MaxValue)]
        public int VehicleManufacturingYear { get; set; }

        public JobEnums.JOBCATEGORY JobCategory { get; set; }

        public string ShortDamageDesc { get; set; }

        [Range(1, 10)]
        public int DamageSeverity { get; set; }

        public JobEnums.JOBSTATE JobState { get; set; }

        public string JobLog { get; set; }

        public bool ChangeJobState(JobEnums.JOBSTATE newState)
        {
            if (newState < JobState)
            {
                return false;
            }

            if (newState == JobEnums.JOBSTATE.DONE && JobLog.Length == 0)
            {
                return false;
            }

            JobState = newState;
            return true;
        }

        public static float JobHourEstimation(int VehicleManufacturingYear, JobEnums.JOBCATEGORY JobCategory, int DamageSeverity, List<Job> OngoingJobList)
        {
            int categoryVal;
            float vehicleAgeVal;
            float damageSeverityVal;
            float availabiliyVal;

            int vehicleAge = DateTime.Now.Year - VehicleManufacturingYear;

            switch (JobCategory)
            {
                case JobEnums.JOBCATEGORY.KAROSSZÉRIA:
                    categoryVal = 3;
                    break;
                case JobEnums.JOBCATEGORY.MOTOR:
                    categoryVal = 8;
                    break;
                case JobEnums.JOBCATEGORY.FUTOMU:
                    categoryVal = 6;
                    break;
                case JobEnums.JOBCATEGORY.FEKBERENDEZES:
                    categoryVal = 4;
                    break;
                default:
                    categoryVal = 1;
                    break;
            }

            if (vehicleAge <= 5)
            {
                vehicleAgeVal = 0.5f;
            }
            else if (vehicleAge > 5 && vehicleAge < 10)
            {
                vehicleAgeVal = 1;
            }
            else if (vehicleAge >= 10 && vehicleAge < 20)
            {
                vehicleAgeVal = 1.5f;
            }
            else
            {
                vehicleAgeVal = 2;
            }

            if (DamageSeverity == 1 || DamageSeverity == 2)
            {
                damageSeverityVal = 0.2f;
            }
            else if (DamageSeverity == 3 || DamageSeverity == 4)
            {
                damageSeverityVal = 0.4f;
            }
            else if (DamageSeverity >= 5 && DamageSeverity <= 7)
            {
                damageSeverityVal = 0.6f;
            }
            else if (DamageSeverity == 8 || DamageSeverity == 9)
            {
                damageSeverityVal = 0.8f;
            }
            else
            {
                damageSeverityVal = 1;
            }

            int jobCounter = 0;

            foreach (var work in OngoingJobList)
            {
                if (work.JobState != JobEnums.JOBSTATE.DONE)
                {
                    jobCounter++;
                }
            }

            if (jobCounter >= 0 && jobCounter < 2)
            {
                availabiliyVal = 1;
            }
            else if (jobCounter >= 2 && jobCounter < 5)
            {
                availabiliyVal = 1.2f;
            }
            else if (jobCounter >= 5 && jobCounter < 7)
            {
                availabiliyVal = 1.4f;
            }
            else
            {
                availabiliyVal = 2;
            }

            return categoryVal * vehicleAgeVal * damageSeverityVal * availabiliyVal;
        }
    }
}
