using System;
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;
//using F1Gest.Services;
using NUnit.Framework;

namespace F1GestObjectDesignTest
{
    // Pruebas de los constructores y propiedades de Contract.
    // El método Dismiss() queda fuera de estas pruebas de diseño de objetos.
    public class ContractTests
    {
        private static readonly DateTime ContractStart = DateTime.Today.AddYears(-1);
        private static readonly DateTime ContractEnd = DateTime.Today.AddYears(1);
        private const DriverRole Role = DriverRole.Main;

        private static Driver CreateDriver() => new Driver("VER", "Max Verstappen", "Holandés", 3);
        private static Team CreateTeam() => new Team("Austria", "Red Bull Racing", "Laurent Mekies");

        [Test]
        public void DefaultConstructor_InitializesEmptyParticipations()
        {
            Contract contract = new Contract();

            Assert.That(contract.Participations, Is.Not.Null, "Participations collection not initialized. Patch the problem adding: Participations = new List<Participation>(); in the constructor without parameters.");
            Assert.That(contract.Participations, Is.Empty, "Participations should be empty after construction.");
        }

        [Test]
        public void Constructor_SetsPropertiesAndReferences()
        {
            Driver driver = CreateDriver();
            Team team = CreateTeam();

            Contract contract = new Contract(ContractEnd, Role, ContractStart, driver, team);

            Assert.That(contract.Start, Is.EqualTo(ContractStart), "Start not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(contract.EndContract, Is.EqualTo(ContractEnd), "EndContract not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(contract.Role, Is.EqualTo(Role), "Role not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(contract.Driver, Is.SameAs(driver), "Driver not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(contract.Team, Is.SameAs(team), "Team not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
        }

        [Test]
        public void Constructor_InitializesEmptyParticipations()
        {
            Contract contract = new Contract(ContractEnd, Role, ContractStart, CreateDriver(), CreateTeam());

            Assert.That(contract.Participations, Is.Not.Null, "Participations collection not initialized. Patch the problem adding: Participations = new List<Participation>(); to the constructor with parameters.");
            Assert.That(contract.Participations, Is.Empty, "Participations should be empty after construction.");
        }

 /*       [Test]
        public void Constructor_ThrowsServiceException_WhenTodayIsBeforeStart()
        {
            DateTime futureStart = DateTime.Today.AddYears(1);
            DateTime futureEnd = DateTime.Today.AddYears(2);

            Assert.That(() => new Contract(futureEnd, Role, futureStart, CreateDriver(), CreateTeam()),
                Throws.TypeOf<ServiceException>(),
                "The constructor should throw a ServiceException when today's date is earlier than Start, since the contract dates must contain the current day.");
        }

        [Test]
        public void Constructor_ThrowsServiceException_WhenTodayIsAfterEndContract()
        {
            DateTime pastStart = DateTime.Today.AddYears(-2);
            DateTime pastEnd = DateTime.Today.AddYears(-1);

            Assert.That(() => new Contract(pastEnd, Role, pastStart, CreateDriver(), CreateTeam()),
                Throws.TypeOf<ServiceException>(),
                "The constructor should throw a ServiceException when today's date is later than EndContract, since the contract dates must contain the current day.");
        }
 */
        [Test]
        public void Role_CanBeSetAndRetrieved()
        {
            Contract contract = new Contract(ContractEnd, Role, ContractStart, CreateDriver(), CreateTeam());

            contract.Role = DriverRole.Secondary;

            Assert.That(contract.Role, Is.EqualTo(DriverRole.Secondary), "Role property does not return the value assigned through its setter.");
        }

        [Test]
        public void Participations_CanBeAssignedDirectly()
        {
            Driver driver = CreateDriver();
            Team team = CreateTeam();
            Contract contract = new Contract(ContractEnd, Role, ContractStart, driver, team);
            F1Championship championship = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            Circuit circuit = new Circuit("Australia", 5.303, "Albert Park");
            Race race = new Race(DateTime.Today, 58, championship, circuit);
            Participation participation = new Participation(contract, race);

            contract.Participations = new List<Participation> { participation };

            Assert.That(contract.Participations, Has.Count.EqualTo(1), "Participations collection should contain exactly the participation that was assigned to it.");
            Assert.That(contract.Participations.First(), Is.SameAs(participation), "Participations collection does not contain the same participation instance that was assigned to it.");
        }
    }
}
