using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Driver
    {
        public Driver()
        {
            // Colecciones
            Contracts = new List<Contract>();
        }

        public Driver(string code, string name, string nationality, int number) : this()
        {
            this.Code = code;
            this.Name = name;
            this.Nationality = nationality;
            this.Number = number;
        }
    }
}
