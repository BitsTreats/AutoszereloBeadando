using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoszereloFeketeAkosApi.Models
{
    public class Work
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int ClientNum { get; set; }
        [RegularExpression("[A-Z]{3}-[0-9]{3}")]
        public string VehicleLicensePlate { get; set; }
        [Range(1900, int.MaxValue)]
        public int VehicleManufacturingYear { get; set; }
        public enum WORKCATEGORY
        {
            KAROSSZÉRIA,
            MOTOR,
            FUTOMU,
            FEKBERENDEZES
        }

        public WORKCATEGORY WorkCategory;

        public string ShortDamageDesc;

        [Range(1, 10)]
        public int DamageSeverity;
        
        public enum WORKSTATE
        {
            PREPARING = 1,
            INPROGRESS = 2,
            DONE = 3
        }

        public WORKSTATE WorkState;

        public string WorkLog;

        public bool ChangeWorkState(WORKSTATE newState)
        {
            if (newState < WorkState)
            {
                return false;
            }

            if (newState == WORKSTATE.DONE && WorkLog.Length == 0)
            {
                return false;
            }

            WorkState = newState;
            return true;
        }

        public static float WorkHourEstimation(int VehicleManufacturingYear, WORKCATEGORY WorkCategory, int DamageSeverity, List<Work> OngoingWorkList)
        {
            int categoryVal;
            float vehicleAgeVal;
            float damageSeverityVal;
            float availabiliyVal;

            int vehicleAge = DateTime.Now.Year - VehicleManufacturingYear;

            switch (WorkCategory)
            {
                case WORKCATEGORY.KAROSSZÉRIA:
                    categoryVal = 3;
                    break;
                case WORKCATEGORY.MOTOR:
                    categoryVal = 8;
                    break;
                case WORKCATEGORY.FUTOMU:
                    categoryVal = 6;
                    break;
                case WORKCATEGORY.FEKBERENDEZES:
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

            int workCounter = 0;

            foreach (var work in OngoingWorkList)
            {
                if (work.WorkState != WORKSTATE.DONE)
                {
                    workCounter++;
                }
            }

            if (workCounter >= 0 && workCounter < 2)
            {
                availabiliyVal = 1;
            }
            else if (workCounter >= 2 && workCounter < 5)
            {
                availabiliyVal = 1.2f;
            }
            else if (workCounter >= 5 && workCounter < 7)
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
