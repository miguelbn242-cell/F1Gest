using System;
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;
//using F1Gest.Services;
using NUnit.Framework;

namespace F1GestObjectDesignTest
{
    // Pruebas de los constructores y propiedades de Participation.
    public class ParticipationTests
    {
        private static readonly DateTime ContractStart = DateTime.Today.AddYears(-1);
        private static readonly DateTime ContractEnd = DateTime.Today.AddYears(1);

        private static Contract CreateContract()
        {
            Driver driver = new Driver("VER", "Max Verstappen", "Holandés", 3);
            Team team = new Team("Austria", "Red Bull Racing", "Laurent Mekies");
            return new Contract(ContractEnd, DriverRole.Main, ContractStart, driver, team);
        }

        private static Race CreateRace(DateTime date)
        {
            F1Championship championship = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            Circuit circuit = new Circuit("Australia", 5.303, "Albert Park");
            return new Race(date, 58, championship, circuit);
        }

        [Test]
        public void DefaultConstructor_InitializesEmptyCollections()
        {
            Participation participation = new Participation();

            Assert.That(participation.Events, Is.Not.Null, "Events collection not initialized. Patch the problem adding: Events = new List<Event>(); in the constructor without parameters.");
            Assert.That(participation.Events, Is.Empty, "Events should be empty after construction.");
            Assert.That(participation.Penalties, Is.Not.Null, "Penalties collection not initialized. Patch the problem adding: Penalties = new List<Penalty>(); in the constructor without parameters.");
            Assert.That(participation.Penalties, Is.Empty, "Penalties should be empty after construction.");
        }

        [Test]
        public void Constructor_SetsContractAndRace()
        {
            Contract contract = CreateContract();
            Race race = CreateRace(DateTime.Today);

            Participation participation = new Participation(contract, race);

            Assert.That(participation.Contract, Is.SameAs(contract), "Contract not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(participation.Race, Is.SameAs(race), "Race not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
        }

        [Test]
        public void Constructor_InitializesEmptyCollections()
        {
            Participation participation = new Participation(CreateContract(), CreateRace(DateTime.Today));

            Assert.That(participation.Events, Is.Not.Null, "Events collection not initialized. Patch the problem adding: Events = new List<Event>(); to the constructor with parameters.");
            Assert.That(participation.Events, Is.Empty, "Events should be empty after construction.");
            Assert.That(participation.Penalties, Is.Not.Null, "Penalties collection not initialized. Patch the problem adding: Penalties = new List<Penalty>(); to the constructor with parameters.");
            Assert.That(participation.Penalties, Is.Empty, "Penalties should be empty after construction.");
        }

        [Test]
        public void Constructor_SetsStatusToNone()
        {
            Participation participation = new Participation(CreateContract(), CreateRace(DateTime.Today));

            Assert.That(participation.Status, Is.EqualTo(ResultStatus.None), "Status should default to ResultStatus.None until the race has finished and the result is known.");
        }
       
        // Eliminado de la primera versión de las pruebas porque los alumnos no tienen la clase ServiceException en las sesiones 2 y 3
       /* [Test]
        public void Constructor_ThrowsServiceException_WhenRaceDateOutsideContract()
        {
            Contract contract = CreateContract();
            Race race = CreateRace(ContractEnd.AddDays(1));

            Assert.That(() => new Participation(contract, race), Throws.TypeOf<ServiceException>(),
                "The constructor should throw a ServiceException when the race date falls outside the driver's contract dates, since a driver cannot participate in a race without a valid contract for that date.");
        }

        [Test]
        public void Constructor_ThrowsServiceException_WhenDriverAlreadyHasParticipationInRace()
        {
            Contract contract = CreateContract();
            Race race = CreateRace(DateTime.Today);
            Participation existing = new Participation(contract, race);
            race.Participations = new List<Participation> { existing };

            Assert.That(() => new Participation(contract, race), Throws.TypeOf<ServiceException>(),
                "The constructor should throw a ServiceException when the driver already has a participation registered in the same race, since a driver cannot participate twice in the same race.");
        }
       */
        [Test]
        public void Points_CanBeSetAndRetrieved()
        {
            Participation participation = new Participation(CreateContract(), CreateRace(DateTime.Today));

            participation.Points = 25;

            Assert.That(participation.Points, Is.EqualTo(25), "Points property does not return the value assigned through its setter.");
        }

        [Test]
        public void FinalRacePosition_CanBeSetAndRetrieved()
        {
            Participation participation = new Participation(CreateContract(), CreateRace(DateTime.Today));

            participation.FinalRacePosition = 1;

            Assert.That(participation.FinalRacePosition, Is.EqualTo(1), "FinalRacePosition property does not return the value assigned through its setter.");
        }

        [Test]
        public void Status_CanBeSetAndRetrieved()
        {
            Participation participation = new Participation(CreateContract(), CreateRace(DateTime.Today));

            participation.Status = ResultStatus.Finished;

            Assert.That(participation.Status, Is.EqualTo(ResultStatus.Finished), "Status property does not return the value assigned through its setter.");
        }

        [Test]
        public void Events_CanBeAssignedDirectly()
        {
            Participation participation = new Participation(CreateContract(), CreateRace(DateTime.Today));
            Race race = CreateRace(DateTime.Today);
            Event evt = new Event("Comienzo de la carrera", 0, DateTime.Today, race);

            participation.Events = new List<Event> { evt };

            Assert.That(participation.Events, Has.Count.EqualTo(1), "Events collection should contain exactly the event that was assigned to it.");
            Assert.That(participation.Events.First(), Is.SameAs(evt), "Events collection does not contain the same event instance that was assigned to it.");
        }

        [Test]
        public void Penalties_CanBeAssignedDirectly()
        {
            Participation participation = new Participation(CreateContract(), CreateRace(DateTime.Today));
            Race race = CreateRace(DateTime.Today);
            Noted noted = new Noted("Salida de pista", 12, DateTime.Today, IncidentType.OffTrack, race);
            Penalty penalty = new Penalty(PenaltyApplication.Driver, PenaltyType.FiveSeconds, noted, participation);

            participation.Penalties = new List<Penalty> { penalty };

            Assert.That(participation.Penalties, Has.Count.EqualTo(1), "Penalties collection should contain exactly the penalty that was assigned to it.");
            Assert.That(participation.Penalties.First(), Is.SameAs(penalty), "Penalties collection does not contain the same penalty instance that was assigned to it.");
        }
    }
}
