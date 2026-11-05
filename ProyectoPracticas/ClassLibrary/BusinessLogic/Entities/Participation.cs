using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Participation
    {
        public Participation()
        {
            // Colecciones
            Events = new List<Event>();
            Penalties = new List<Penalty>();
        }

        public Participation(Contract contract, Race race) : this()
        {
            // No se le da valor a Id porque se lo dará EF
            // FinalRacePosition, Points y RaceTime no se conocen hasta que acaba la carrera
            this.RaceTime = null;
            this.Status = ResultStatus.None;

            // Relaciones a 1
            this.Contract = contract;
            this.Race = race;
        }
    }
}
