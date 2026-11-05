using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Race
    {
        public Race()
        {
            // Colecciones
            Events = new List<Event>();
            Participations = new List<Participation>();
        }

        public Race(DateTime date, int laps, F1Championship championship, Circuit circuit) : this()
        {
            // No se le da valor a Id porque se lo dará EF
            this.Date = date;
            this.Laps = laps;

            // Relaciones a 1
            this.Championship = championship;
            this.Circuit = circuit;
        }
    }
}
