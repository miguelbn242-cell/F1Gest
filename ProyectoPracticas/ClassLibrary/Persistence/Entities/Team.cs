using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Team
    {
        public string Name
        {
            get;
            set;
        }

        public string Headquarter
        {
            get;
            set;
        }

        public string TeamPrincipal
        {
            get;
            set;
        }

        public virtual ICollection<Contract> Contracts
        {
            get;
            set;
        }
    }
}
