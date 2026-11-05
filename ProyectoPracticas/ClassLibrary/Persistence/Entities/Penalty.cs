using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Penalty
    {
        public int Id
        {
            get;
            set;
        }

        public PenaltyApplication Application
        {
            get;
            set;
        }

        public PenaltyType Type
        {
            get;
            set;
        }

        public bool ServedDuringRace
        {
            get;
            set;
        }

        public virtual Noted NotedEvent
        {
            get;
            set;
        }

        public virtual Participation Participation
        {
            get;
            set;
        }
    }
}
