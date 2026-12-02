using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Penalty
    {
        public Penalty()
        {
        }

        public Penalty(PenaltyApplication application, PenaltyType type, Noted notedEvent, Participation participation)
        {
            // No se le da valor a Id porque se lo dará EF
            this.Application = application;
            this.Type = type;
            this.ServedDuringRace = false;
                
            // Relaciones a 1
            this.NotedEvent = notedEvent;
            this.Participation = participation;
        }
    }
}
