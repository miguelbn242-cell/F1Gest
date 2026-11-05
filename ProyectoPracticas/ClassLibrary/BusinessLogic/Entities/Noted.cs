using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Noted
    {
        public Noted() : base()
        {
        }

        public Noted(string description, int lap, DateTime timeStamp, IncidentType incidentType, Race race) : base(description, lap, timeStamp, race)
        {
            this.IncidentType = incidentType;
            this.Investigated = UnderInvestigation.None;
        }
    }
}
