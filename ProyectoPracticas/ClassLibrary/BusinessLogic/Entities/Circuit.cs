using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Circuit
    {
        public Circuit()
        {
            // Colecciones
            Races = new List<Race>();
        }

        public Circuit(string country, double kms, string name) : this()
        {
            this.Country = country;
            this.Kms = kms;
            this.Name = name;
        }
    }
}
