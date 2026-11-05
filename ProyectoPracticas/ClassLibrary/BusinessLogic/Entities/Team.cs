using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Team
    {
        public Team()
        {
            // Colecciones
            Contracts = new List<Contract>();
        }

        public Team(string headquarter, string name, string teamPrincipal) : this()
        {
            this.Headquarter = headquarter;
            this.Name = name;
            this.TeamPrincipal = teamPrincipal;
        }
    }
}
