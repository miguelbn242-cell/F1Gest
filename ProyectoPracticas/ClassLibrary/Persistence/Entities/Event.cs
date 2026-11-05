using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Event
    {
        public DateTime TimeStamp
        {
            get;
            set;
        }

        public string Description
        {
            get;
            set;
        }

        public int Id
        {
            get;
            set;
        }

        public int Lap
        {
            get;
            set;
        }
        [Required]
        public virtual Race Race
        {
            get;
            set;
        }

        public virtual ICollection<Participation> InvolvedParticipants
        {
            get;
            set;
        }
    }
}
