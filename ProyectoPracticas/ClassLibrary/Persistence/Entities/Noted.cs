using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Noted : Event
    {
        public UnderInvestigation Investigated
        {
            get;
            set;
        }

        public IncidentType IncidentType
        {
            get;
            set;
        }

        public virtual Penalty Penalty
        {
            get;
            set;
        }
    }
}
