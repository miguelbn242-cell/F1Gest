using System;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestObjectDesignTest
{
    // Pruebas de los constructores y propiedades de Penalty.
    public class PenaltyTests
    {
        private const PenaltyApplication Application = PenaltyApplication.Driver;
        private const PenaltyType Type = PenaltyType.FiveSeconds;

        private static Noted CreateNotedEvent()
        {
            F1Championship championship = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            Circuit circuit = new Circuit("Australia", 5.303, "Albert Park");
            Race race = new Race(new DateTime(2026, 3, 8), 58, championship, circuit);
            return new Noted("Salida de pista de Verstappen", 12, new DateTime(2026, 3, 8, 15, 20, 0), IncidentType.OffTrack, race);
        }

        private static Participation CreateParticipation()
        {
            Driver driver = new Driver("VER", "Max Verstappen", "Holandés", 3);
            Team team = new Team("Austria", "Red Bull Racing", "Laurent Mekies");
            Contract contract = new Contract(DateTime.Today.AddYears(1), DriverRole.Main, DateTime.Today.AddYears(-1), driver, team);
            F1Championship championship = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            Circuit circuit = new Circuit("Australia", 5.303, "Albert Park");
            Race race = new Race(DateTime.Today, 58, championship, circuit);
            return new Participation(contract, race);
        }

        [Test]
        public void DefaultConstructor_Works()
        {
            Penalty penalty = new Penalty();

            Assert.That(penalty, Is.Not.Null, "Penalty: default constructor must exist.");
        }

        [Test]
        public void Constructor_SetsPropertiesAndReferences()
        {
            Noted notedEvent = CreateNotedEvent();
            Participation participation = CreateParticipation();

            Penalty penalty = new Penalty(Application, Type, notedEvent, participation);

            Assert.That(penalty.Application, Is.EqualTo(Application), "Application not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(penalty.Type, Is.EqualTo(Type), "Type not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(penalty.NotedEvent, Is.SameAs(notedEvent), "NotedEvent not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(penalty.Participation, Is.SameAs(participation), "Participation not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
        }

        [Test]
        public void Constructor_SetsServedDuringRaceToFalse()
        {
            Penalty penalty = new Penalty(Application, Type, CreateNotedEvent(), CreateParticipation());

            Assert.That(penalty.ServedDuringRace, Is.False, "ServedDuringRace should be initialized to false, since it is not known yet whether the penalty will be served during or after the race.");
        }

        [Test]
        public void ServedDuringRace_CanBeSetAndRetrieved()
        {
            Penalty penalty = new Penalty(Application, Type, CreateNotedEvent(), CreateParticipation());

            penalty.ServedDuringRace = true;

            Assert.That(penalty.ServedDuringRace, Is.True, "ServedDuringRace property does not return the value assigned through its setter.");
        }

        [Test]
        public void Type_CanBeSetAndRetrieved()
        {
            Penalty penalty = new Penalty(Application, Type, CreateNotedEvent(), CreateParticipation());

            penalty.Type = PenaltyType.Disqualification;

            Assert.That(penalty.Type, Is.EqualTo(PenaltyType.Disqualification), "Type property does not return the value assigned through its setter.");
        }

        [Test]
        public void Application_CanBeSetAndRetrieved()
        {
            Penalty penalty = new Penalty(Application, Type, CreateNotedEvent(), CreateParticipation());

            penalty.Application = PenaltyApplication.Team;

            Assert.That(penalty.Application, Is.EqualTo(PenaltyApplication.Team), "Application property does not return the value assigned through its setter.");
        }
    }
}
