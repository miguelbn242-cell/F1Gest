using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Contract
    {
        public DateTime Start
        {
            get;
            set;
        }

        public DateTime EndContract
        {
            get;
            set;
        }

        public DriverRole Role
        {
            get;
            set;
        }

        public int Id
        {
            get;
            set;
        }
        [Required]
        public virtual Driver Driver
        {
            get;
            set;
        }
        [Required]
        public virtual Team Team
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
