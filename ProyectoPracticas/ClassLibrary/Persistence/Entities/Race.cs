using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Race
    {
        [Key]
        public int Id
        {
            get;
            set;
        }

        public int Laps
        {
            get;
            set;
        }

        public DateTime Date
        {
            get;
            set;
        }
        [Required]
        public virtual F1Championship Championship
        {
            get;
            set;
        }
        [Required]
        public virtual Circuit Circuit
        {
            get;
            set;
        }

        public virtual ICollection<Event> Events
        {
            get;
            set;
        }

        public virtual ICollection<Participation> Participations
        {
            get;
            set;
        }
    }
}
