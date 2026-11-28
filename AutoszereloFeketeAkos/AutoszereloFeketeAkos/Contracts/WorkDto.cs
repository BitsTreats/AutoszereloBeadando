using AutoszereloFeketeAkosApi.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class WorkDto
    {
        public int Id { get; set; }

        public Work.WORKCATEGORY WorkCategory;

        public Work.WORKSTATE WorkState;

        public float WorkTimeInHours { get; set; }
    }
}
