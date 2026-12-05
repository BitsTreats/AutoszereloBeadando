using System;
using System.Collections.Generic;
using System.Text;
using static AutoszereloFeketeAkosApi.Contracts.JobHelper;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class JobHelper
    {
        public enum JOBCATEGORY
        {
            KAROSSZÉRIA,
            MOTOR,
            FUTOMU,
            FEKBERENDEZES
        }

        public enum JOBSTATE
        {
            PREPARING = 1,
            INPROGRESS = 2,
            DONE = 3
        }

        public static float JobHourEstimation(int VehicleManufacturingYear, JobHelper.JOBCATEGORY JobCategory, int DamageSeverity, int numberOfOngoingJobs)
        {
            int categoryVal;
            float vehicleAgeVal;
            float damageSeverityVal;
            float availabiliyVal;

            int vehicleAge = DateTime.Now.Year - VehicleManufacturingYear;

            switch (JobCategory)
            {
                case JobHelper.JOBCATEGORY.KAROSSZÉRIA:
                    categoryVal = 3;
                    break;
                case JobHelper.JOBCATEGORY.MOTOR:
                    categoryVal = 8;
                    break;
                case JobHelper.JOBCATEGORY.FUTOMU:
                    categoryVal = 6;
                    break;
                case JobHelper.JOBCATEGORY.FEKBERENDEZES:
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

            if (numberOfOngoingJobs >= 0 && numberOfOngoingJobs < 2)
            {
                availabiliyVal = 1;
            }
            else if (numberOfOngoingJobs >= 2 && numberOfOngoingJobs < 5)
            {
                availabiliyVal = 1.2f;
            }
            else if (numberOfOngoingJobs >= 5 && numberOfOngoingJobs < 7)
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
