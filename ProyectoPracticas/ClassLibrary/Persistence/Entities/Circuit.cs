using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Circuit
    {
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
