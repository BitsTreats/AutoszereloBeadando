using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class WorkDto
    {
        public int Id { get; set; }

        public WorkEnums.WORKCATEGORY WorkCategory;

        public WorkEnums.WORKSTATE WorkState;

        public float WorkTimeInHours { get; set; }
    }
}
