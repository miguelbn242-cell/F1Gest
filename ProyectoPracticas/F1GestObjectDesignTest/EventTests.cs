using System;
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestObjectDesignTest
{
    // Pruebas de los constructores y propiedades de Event.
    // Los métodos AddParticipant() y RemoveParticipation() quedan fuera de estas pruebas de diseño de objetos.
    public class EventTests
    {
        private const string Description = "Comienzo de la carrera";
        private const int Lap = 0;
        private static readonly DateTime TimeStamp = new DateTime(2026, 3, 8, 15, 0, 0);

        private static Race CreateRace()
        {
            F1Championship championship = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            Circuit circuit = new Circuit("Australia", 5.303, "Albert Park");
            return new Race(new DateTime(2026, 3, 8), 58, championship, circuit);
        }

        [Test]
        public void DefaultConstructor_InitializesEmptyInvolvedParticipants()
        {
            Event evt = new Event();

            Assert.That(evt.InvolvedParticipants, Is.Not.Null, "InvolvedParticipants collection not initialized. Patch the problem adding: InvolvedParticipants = new List<Participation>(); in the constructor without parameters.");
            Assert.That(evt.InvolvedParticipants, Is.Empty, "InvolvedParticipants should be empty after construction.");
        }

        [Test]
        public void Constructor_SetsProperties()
        {
            Race race = CreateRace();

            Event evt = new Event(Description, Lap, TimeStamp, race);

            Assert.That(evt.Description, Is.EqualTo(Description), "Description not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(evt.Lap, Is.EqualTo(Lap), "Lap not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(evt.TimeStamp, Is.EqualTo(TimeStamp), "TimeStamp not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(evt.Race, Is.SameAs(race), "Race not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
        }

        [Test]
        public void Constructor_InitializesEmptyInvolvedParticipants()
        {
            Event evt = new Event(Description, Lap, TimeStamp, CreateRace());

            Assert.That(evt.InvolvedParticipants, Is.Not.Null, "InvolvedParticipants collection not initialized. Patch the problem adding: InvolvedParticipants = new List<Participation>(); to the constructor with parameters.");
            Assert.That(evt.InvolvedParticipants, Is.Empty, "InvolvedParticipants should be empty after construction.");
        }

        [Test]
        public void Description_CanBeSetAndRetrieved()
        {
            Event evt = new Event(Description, Lap, TimeStamp, CreateRace());

            evt.Description = "Paso por línea de meta";

            Assert.That(evt.Description, Is.EqualTo("Paso por línea de meta"), "Description property does not return the value assigned through its setter.");
        }

        [Test]
        public void Lap_CanBeSetAndRetrieved()
        {
            Event evt = new Event(Description, Lap, TimeStamp, CreateRace());

            evt.Lap = 1;

            Assert.That(evt.Lap, Is.EqualTo(1), "Lap property does not return the value assigned through its setter.");
        }

        [Test]
        public void TimeStamp_CanBeSetAndRetrieved()
        {
            Event evt = new Event(Description, Lap, TimeStamp, CreateRace());
            DateTime newTimeStamp = TimeStamp.AddMinutes(2);

            evt.TimeStamp = newTimeStamp;

            Assert.That(evt.TimeStamp, Is.EqualTo(newTimeStamp), "TimeStamp property does not return the value assigned through its setter.");
        }

        [Test]
        public void InvolvedParticipants_CanBeAssignedDirectly()
        {
            Event evt = new Event(Description, Lap, TimeStamp, CreateRace());
            Driver driver = new Driver("VER", "Max Verstappen", "Holandés", 3);
            Team team = new Team("Austria", "Red Bull Racing", "Laurent Mekies");
            Contract contract = new Contract(DateTime.Today.AddYears(1), DriverRole.Main, DateTime.Today.AddYears(-1), driver, team);
            Participation participation = new Participation(contract, CreateRace());

            evt.InvolvedParticipants = new List<Participation> { participation };

            Assert.That(evt.InvolvedParticipants, Has.Count.EqualTo(1), "InvolvedParticipants collection should contain exactly the participation that was assigned to it.");
            Assert.That(evt.InvolvedParticipants.First(), Is.SameAs(participation), "InvolvedParticipants collection does not contain the same participation instance that was assigned to it.");
        }
    }
}
