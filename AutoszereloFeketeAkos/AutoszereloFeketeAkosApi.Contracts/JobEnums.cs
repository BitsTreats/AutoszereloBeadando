using System;
using System.Collections.Generic;
using System.Text;
using static AutoszereloFeketeAkosApi.Contracts.JobEnums;

namespace AutoszereloFeketeAkosApi.Contracts
{
    public class JobEnums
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
    }
}
