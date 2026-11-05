using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Contract
    {
        public Contract()
        {
            // Colecciones
            Participations = new List<Participation>();
        }

        public Contract(DateTime endContract, DriverRole role, DateTime start, Driver driver, Team team) : this()
        {
            // No se le da valor a Id porque se lo dará EF
            this.EndContract = endContract;
            this.Role = role;
            this.Start = start;

            // Relaciones a 1
            this.Driver = driver;
            this.Team = team;
        }
    }
}
