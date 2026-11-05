using System.Linq;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    public class ContractTests : BaseTest
    {
        [Test]
        public void StoresInitialData()
        {
            Driver driver = TestData.CreateDriver();
            dal.Insert(driver);
            Team team = TestData.CreateTeam();
            dal.Insert(team);
            dal.Commit();

            Contract contract = TestData.CreateContract(driver, team);
            dal.Insert(contract);
            dal.Commit();

            Contract fromDB = NewDalForVerification().GetAll<Contract>()
                .FirstOrDefault(c => c.Id == contract.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos ningún Contract con Id = " + contract.Id + ". El contrato no se ha almacenado correctamente.");
            Assert.That(fromDB.Start, Is.EqualTo(TestData.EXPECTED_CONTRACT_START),
                "La propiedad Start de Contract no se ha almacenado correctamente.");
            Assert.That(fromDB.EndContract, Is.EqualTo(TestData.EXPECTED_CONTRACT_END),
                "La propiedad EndContract de Contract no se ha almacenado correctamente.");
            Assert.That(fromDB.Role, Is.EqualTo(TestData.EXPECTED_CONTRACT_ROLE),
                "La propiedad Role de Contract no se ha almacenado correctamente.");
            Assert.That(fromDB.Driver, Is.Not.Null,
                "La referencia Driver de Contract no se ha almacenado correctamente (es null).");
            Assert.That(fromDB.Driver.Code, Is.EqualTo(TestData.EXPECTED_DRIVER_CODE),
                "La referencia Driver de Contract no apunta al piloto esperado.");
            Assert.That(fromDB.Team, Is.Not.Null,
                "La referencia Team de Contract no se ha almacenado correctamente (es null).");
            Assert.That(fromDB.Team.Name, Is.EqualTo(TestData.EXPECTED_TEAM_NAME),
                "La referencia Team de Contract no apunta al equipo esperado.");
            Assert.That(fromDB.Participations, Is.Not.Null,
                "La colección Participations de Contract no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Participations, Is.Empty,
                "La colección Participations de Contract debería estar vacía porque no se ha asociado ninguna participación.");
        }

        [Test]
        public void StoresDataWithRelations()
        {
            Driver driver = TestData.CreateDriver();
            dal.Insert(driver);
            Team team = TestData.CreateTeam();
            dal.Insert(team);
            dal.Commit();

            Contract contract = TestData.CreateContract(driver, team);
            dal.Insert(contract);
            dal.Commit();

            F1Championship championship = TestData.CreateChampionship();
            dal.Insert(championship);
            Circuit circuit = TestData.CreateCircuit();
            dal.Insert(circuit);
            dal.Commit();

            Race race = TestData.CreateRace(championship, circuit);
            dal.Insert(race);
            dal.Commit();

            Participation participation = TestData.CreateParticipation(contract, race);
            dal.Insert(participation);
            dal.Commit();

            Contract fromDB = NewDalForVerification().GetAll<Contract>()
                .FirstOrDefault(c => c.Id == contract.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos el Contract insertado.");
            Assert.That(fromDB.Participations, Is.Not.Null,
                "La colección Participations de Contract no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Participations.Any(p => p.Id == participation.Id), Is.True,
                "La relación bidireccional Contract-Participation no se ha almacenado correctamente: la participación insertada no aparece en la colección Participations del contrato recuperado.");
        }

        [Test]
        public void DriverAndTeamAreRequiredInContract()
        {
            var propDriver = typeof(Contract).GetProperty("Driver");
            Assert.That(propDriver, Is.Not.Null, "No se ha encontrado la propiedad Driver en la clase Contract.");
            bool driverRequired = propDriver.GetCustomAttributes(typeof(RequiredAttribute), true).Any();
            Assert.That(driverRequired, Is.True, "La propiedad Driver de Contract debe estar anotada con [Required].");

            var propTeam = typeof(Contract).GetProperty("Team");
            Assert.That(propTeam, Is.Not.Null, "No se ha encontrado la propiedad Team en la clase Contract.");
            bool teamRequired = propTeam.GetCustomAttributes(typeof(RequiredAttribute), true).Any();
            Assert.That(teamRequired, Is.True, "La propiedad Team de Contract debe estar anotada con [Required].");
        }
    }
}
