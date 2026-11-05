using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        [Required]
        public virtual Noted NotedEvent
        {
            get;
            set;
        }
        [Required]
        public virtual Participation Participation
        {
            get;
            set;
        }
    }
}
