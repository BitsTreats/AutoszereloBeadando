using System.ComponentModel.DataAnnotations;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class UpdateWorkRequest
    {
        public int ClientNum { get; set; }
        [RegularExpression("[A-Z]{3}-[0-9]{3}")]
        public string VehicleLicensePlate { get; set; }
        [Range(1900, int.MaxValue)]
        public int VehicleManufacturingYear { get; set; }

        public WorkEnums.WORKCATEGORY WorkCategory;

        public string ShortDamageDesc;

        [Range(1, 10)]
        public int DamageSeverity;

        public WorkEnums.WORKSTATE WorkState;

        public string WorkLog;
    }
}
