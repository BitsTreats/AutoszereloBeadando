using System;
using System.Collections.Generic;
using System.Text;
using static AutoszereloFeketeAkosApi.Contracts.WorkEnums;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class WorkEnums
    {
        public enum WORKCATEGORY
        {
            KAROSSZÉRIA,
            MOTOR,
            FUTOMU,
            FEKBERENDEZES
        }

        public enum WORKSTATE
        {
            PREPARING = 1,
            INPROGRESS = 2,
            DONE = 3
        }
    }
}
