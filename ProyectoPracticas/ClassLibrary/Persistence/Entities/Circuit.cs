using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace F1Gest.Entities
{
    public partial class Circuit
    {
        [Key]
        public string Name
        {
            get;
            set;
        }

        public double Kms
        {
            get;
            set;
        }

        public string Country
        {
            get;
            set;
        }

        public virtual ICollection<Race> Races
        {
            get;
            set;
        }
    }
}
