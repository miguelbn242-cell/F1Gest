using System;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestObjectDesignTest
{
    // Pruebas de los constructores y propiedades de Noted.
    public class NotedTests
    {
        private const string Description = "Salida de pista de Verstappen";
        private const int Lap = 12;
        private static readonly DateTime TimeStamp = new DateTime(2026, 3, 8, 15, 20, 0);
        private const IncidentType Type = IncidentType.OffTrack;

        private static Race CreateRace()
        {
            F1Championship championship = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            Circuit circuit = new Circuit("Australia", 5.303, "Albert Park");
            return new Race(new DateTime(2026, 3, 8), 58, championship, circuit);
        }

        [Test]
        public void InheritsFromEvent()
        {
            Assert.That(typeof(Event).IsAssignableFrom(typeof(Noted)), Is.True, "Noted must inherit from Event.");
        }

        [Test]
        public void DefaultConstructor_InitializesEmptyInvolvedParticipants()
        {
            Noted noted = new Noted();

            Assert.That(noted.InvolvedParticipants, Is.Not.Null, "InvolvedParticipants collection not initialized. Patch the problem calling: base() in the constructor without parameters.");
            Assert.That(noted.InvolvedParticipants, Is.Empty, "InvolvedParticipants should be empty after construction.");
        }

        [Test]
        public void Constructor_SetsInheritedProperties()
        {
            Race race = CreateRace();

            Noted noted = new Noted(Description, Lap, TimeStamp, Type, race);

            Assert.That(noted.Description, Is.EqualTo(Description), "Description not properly initialized. Please check whether you have correctly called base(aDescription, aLap, aTimeStamp, aRace) in the constructor.");
            Assert.That(noted.Lap, Is.EqualTo(Lap), "Lap not properly initialized. Please check whether you have correctly called base(aDescription, aLap, aTimeStamp, aRace) in the constructor.");
            Assert.That(noted.TimeStamp, Is.EqualTo(TimeStamp), "TimeStamp not properly initialized. Please check whether you have correctly called base(aDescription, aLap, aTimeStamp, aRace) in the constructor.");
            Assert.That(noted.Race, Is.SameAs(race), "Race not properly initialized. Please check whether you have correctly called base(aDescription, aLap, aTimeStamp, aRace) in the constructor.");
        }

        [Test]
        public void Constructor_SetsIncidentType()
        {
            Noted noted = new Noted(Description, Lap, TimeStamp, Type, CreateRace());

            Assert.That(noted.IncidentType, Is.EqualTo(Type), "IncidentType not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
        }

        [Test]
        public void Constructor_SetsInvestigatedToNone()
        {
            Noted noted = new Noted(Description, Lap, TimeStamp, Type, CreateRace());

            Assert.That(noted.Investigated, Is.EqualTo(UnderInvestigation.None), "Investigated should default to UnderInvestigation.None until the stewards have reviewed the event.");
        }

        [Test]
        public void Investigated_CanBeSetAndRetrieved()
        {
            Noted noted = new Noted(Description, Lap, TimeStamp, Type, CreateRace());

            noted.Investigated = UnderInvestigation.Yes;

            Assert.That(noted.Investigated, Is.EqualTo(UnderInvestigation.Yes), "Investigated property does not return the value assigned through its setter.");
        }

        [Test]
        public void IncidentType_CanBeSetAndRetrieved()
        {
            Noted noted = new Noted(Description, Lap, TimeStamp, Type, CreateRace());

            noted.IncidentType = IncidentType.Collision;

            Assert.That(noted.IncidentType, Is.EqualTo(IncidentType.Collision), "IncidentType property does not return the value assigned through its setter.");
        }

        [Test]
        public void Penalty_CanBeAssignedDirectly()
        {
            Noted noted = new Noted(Description, Lap, TimeStamp, Type, CreateRace());
            Driver driver = new Driver("VER", "Max Verstappen", "Holandés", 3);
            Team team = new Team("Austria", "Red Bull Racing", "Laurent Mekies");
            Contract contract = new Contract(DateTime.Today.AddYears(1), DriverRole.Main, DateTime.Today.AddYears(-1), driver, team);
            Participation participation = new Participation(contract, CreateRace());
            Penalty penalty = new Penalty(PenaltyApplication.Driver, PenaltyType.FiveSeconds, noted, participation);

            noted.Penalty = penalty;

            Assert.That(noted.Penalty, Is.SameAs(penalty), "Penalty property does not return the value assigned through its setter.");
        }
    }
}
