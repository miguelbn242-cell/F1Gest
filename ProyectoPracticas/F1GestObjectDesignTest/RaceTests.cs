using System;
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestObjectDesignTest
{
    // Pruebas de los constructores y propiedades de Race.
    // Los métodos RemoveParticipation(), EventsNotInvestigated(), EventsInvestigatedNotPenalized(),
    // Penalties() y DNRPenaltiesFor() quedan fuera de estas pruebas de diseño de objetos.
    public class RaceTests
    {
        private static readonly DateTime Date = new DateTime(2026, 3, 8);
        private const int Laps = 58;

        private static F1Championship CreateChampionship() => new F1Championship("https://www.fia.com/regulation/category/110", 2026);
        private static Circuit CreateCircuit() => new Circuit("Australia", 5.303, "Albert Park");

        [Test]
        public void DefaultConstructor_InitializesEmptyParticipations()
        {
            Race race = new Race();

            Assert.That(race.Participations, Is.Not.Null, "Participations collection not initialized. Patch the problem adding: Participations = new List<Participation>(); in the constructor without parameters.");
            Assert.That(race.Participations, Is.Empty, "Participations should be empty after construction.");
        }

        [Test]
        public void Constructor_SetsDateLapsChampionshipAndCircuit()
        {
            F1Championship championship = CreateChampionship();
            Circuit circuit = CreateCircuit();

            Race race = new Race(Date, Laps, championship, circuit);

            Assert.That(race.Date, Is.EqualTo(Date), "Date not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(race.Laps, Is.EqualTo(Laps), "Laps not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(race.Championship, Is.SameAs(championship), "Championship not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(race.Circuit, Is.SameAs(circuit), "Circuit not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
        }

        [Test]
        public void Constructor_InitializesEmptyParticipations()
        {
            Race race = new Race(Date, Laps, CreateChampionship(), CreateCircuit());

            Assert.That(race.Participations, Is.Not.Null, "Participations collection not initialized. Patch the problem adding: Participations = new List<Participation>(); to the constructor with parameters.");
            Assert.That(race.Participations, Is.Empty, "Participations should be empty after construction.");
        }

        [Test]
        public void Laps_CanBeSetAndRetrieved()
        {
            Race race = new Race(Date, Laps, CreateChampionship(), CreateCircuit());

            race.Laps = 60;

            Assert.That(race.Laps, Is.EqualTo(60), "Laps property does not return the value assigned through its setter.");
        }

        [Test]
        public void Date_CanBeSetAndRetrieved()
        {
            Race race = new Race(Date, Laps, CreateChampionship(), CreateCircuit());
            DateTime newDate = Date.AddDays(7);

            race.Date = newDate;

            Assert.That(race.Date, Is.EqualTo(newDate), "Date property does not return the value assigned through its setter.");
        }

        [Test]
        public void Participations_CanBeAssignedDirectly()
        {
            Race race = new Race(Date, Laps, CreateChampionship(), CreateCircuit());
            Driver driver = new Driver("VER", "Max Verstappen", "Holandés", 3);
            Team team = new Team("Austria", "Red Bull Racing", "Laurent Mekies");
            Contract contract = new Contract(DateTime.Today.AddYears(1), DriverRole.Main, DateTime.Today.AddYears(-1), driver, team);
            Participation participation = new Participation(contract, new Race(DateTime.Today, Laps, CreateChampionship(), CreateCircuit()));

            race.Participations = new List<Participation> { participation };

            Assert.That(race.Participations, Has.Count.EqualTo(1), "Participations collection should contain exactly the participation that was assigned to it.");
            Assert.That(race.Participations.First(), Is.SameAs(participation), "Participations collection does not contain the same participation instance that was assigned to it.");
        }

        [Test]
        public void Events_CanBeAssignedDirectly()
        {
            Race race = new Race(Date, Laps, CreateChampionship(), CreateCircuit());
            Event evt = new Event("Comienzo de la carrera", 0, Date, race);

            race.Events = new List<Event> { evt };

            Assert.That(race.Events, Has.Count.EqualTo(1), "Events collection should contain exactly the event that was assigned to it.");
            Assert.That(race.Events.First(), Is.SameAs(evt), "Events collection does not contain the same event instance that was assigned to it.");
        }
    }
}
