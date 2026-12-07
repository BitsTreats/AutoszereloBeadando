using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static AutoszereloFeketeAkosApi.Contracts.JobHelper;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class JobHelper
    {
        public enum JOBCATEGORY
        {
            BODY,
            ENGINE,
            CHASSIS,
            BRAKES
        }

        public enum JOBSTATE
        {
            [Display(Name = "PREPARING")]
            PREPARING = 1,
            [Display(Name = "INPROGRESS")]
            INPROGRESS = 2,
            [Display(Name = "DONE")]
            DONE = 3
        }

        public static JOBSTATE ChangeJobState(JOBSTATE currentState, JOBSTATE newState, string jobLog)
        {
            if (newState < currentState)
            {
                throw new InvalidOperationException("The new state cannot be a previous state!");
            }
            else if (currentState == JOBSTATE.PREPARING && newState != JOBSTATE.INPROGRESS)
            {
                throw new InvalidOperationException("The new state has to be INPROGRESS!");
            }
            else if (newState == JOBSTATE.DONE && jobLog.Length == 0)
            {
                throw new InvalidOperationException("A job is not done if its job log is empty!");
            }

            currentState = newState;
            return currentState;
        }

        public static float JobHourEstimation(int VehicleManufacturingYear, JOBCATEGORY JobCategory, int DamageSeverity, IReadOnlyList<JobDto> jobsList)
        {
            int categoryVal;
            float vehicleAgeVal;
            float damageSeverityVal;
            float availabiliyVal;

            int vehicleAge = DateTime.Now.Year - VehicleManufacturingYear;

            switch (JobCategory)
            {
                case JOBCATEGORY.BODY:
                    categoryVal = 3;
                    break;
                case JOBCATEGORY.ENGINE:
                    categoryVal = 8;
                    break;
                case JOBCATEGORY.CHASSIS:
                    categoryVal = 6;
                    break;
                case JOBCATEGORY.BRAKES:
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

            int numberOfOngoingJobs = 0;

            foreach (var job in jobsList)
            {
                if (job.JobState != JOBSTATE.DONE)
                {
                    numberOfOngoingJobs++;
                }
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
