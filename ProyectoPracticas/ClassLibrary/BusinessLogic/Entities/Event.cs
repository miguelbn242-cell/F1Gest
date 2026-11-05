using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Entities
{
    public partial class Event
    {
        public Event()
        {
            // Colecciones
            InvolvedParticipants = new List<Participation>();
        }

        public Event(string description, int lap, DateTime timeStamp, Race race) : this()
        {
            // No se le da valor a Id porque se lo dará EF
            this.Description = description;
            this.Lap = lap;
            this.TimeStamp = timeStamp;

            // Relaciones a 1
            this.Race = race;

        }
        public void AddParticipant(Participation aParticipation)
        {
            InvolvedParticipants.Add(aParticipation);
        }
    }
}
