using System.Linq;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    public class ParticipationTests : BaseTest
    {
        private Contract InsertContract()
        {
            Driver driver = TestData.CreateDriver();
            dal.Insert(driver);
            Team team = TestData.CreateTeam();
            dal.Insert(team);
            dal.Commit();

            Contract contract = TestData.CreateContract(driver, team);
            dal.Insert(contract);
            dal.Commit();
            return contract;
        }

        private Race InsertRace()
        {
            F1Championship championship = TestData.CreateChampionship();
            dal.Insert(championship);
            Circuit circuit = TestData.CreateCircuit();
            dal.Insert(circuit);
            dal.Commit();

            Race race = TestData.CreateRace(championship, circuit);
            dal.Insert(race);
            dal.Commit();
            return race;
        }

        [Test]
        public void StoresInitialData()
        {
            Contract contract = InsertContract();
            Race race = InsertRace();

            Participation participation = TestData.CreateParticipation(contract, race);
            dal.Insert(participation);
            dal.Commit();

            Participation fromDB = NewDalForVerification().GetAll<Participation>()
                .FirstOrDefault(p => p.Id == participation.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos ninguna Participation con Id = " + participation.Id + ". La participación no se ha almacenado correctamente.");
            Assert.That(fromDB.Contract, Is.Not.Null,
                "La referencia Contract de Participation no se ha almacenado correctamente (es null).");
            Assert.That(fromDB.Contract.Id, Is.EqualTo(contract.Id),
                "La referencia Contract de Participation no apunta al contrato esperado.");
            Assert.That(fromDB.Race, Is.Not.Null,
                "La referencia Race de Participation no se ha almacenado correctamente (es null).");
            Assert.That(fromDB.Race.Id, Is.EqualTo(race.Id),
                "La referencia Race de Participation no apunta a la carrera esperada.");
            Assert.That(fromDB.Events, Is.Not.Null,
                "La colección Events de Participation no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Events, Is.Empty,
                "La colección Events de Participation debería estar vacía porque no se ha asociado ningún evento.");
            Assert.That(fromDB.Penalties, Is.Not.Null,
                "La colección Penalties de Participation no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Penalties, Is.Empty,
                "La colección Penalties de Participation debería estar vacía porque no se ha asociado ninguna penalización.");
        }

        [Test]
        public void StoresDataWithRelations()
        {
            Contract contract = InsertContract();
            Race race = InsertRace();

            Participation participation = TestData.CreateParticipation(contract, race);
            dal.Insert(participation);
            dal.Commit();

            Event ev = TestData.CreateEvent(race);
            ev.AddParticipant(participation);
            dal.Insert(ev);
            dal.Commit();

            Participation fromDB = NewDalForVerification().GetAll<Participation>()
                .FirstOrDefault(p => p.Id == participation.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos la Participation insertada.");
            Assert.That(fromDB.Events, Is.Not.Null,
                "La colección Events de Participation no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Events.Any(e => e.Id == ev.Id), Is.True,
                "La relación bidireccional Participation-Event (muchos a muchos, InvolvedParticipants) no se ha almacenado correctamente: el evento insertado no aparece en la colección Events de la participación recuperada.");
        }

        [Test]
        public void ContractAndRaceAreRequiredInParticipation()
        {
            var propContract = typeof(Participation).GetProperty("Contract");
            Assert.That(propContract, Is.Not.Null, "No se ha encontrado la propiedad Contract en la clase Participation.");
            bool contractRequired = propContract.GetCustomAttributes(typeof(RequiredAttribute), true).Any();
            Assert.That(contractRequired, Is.True, "La propiedad Contract de Participation debe estar anotada con [Required].");

            var propRace = typeof(Participation).GetProperty("Race");
            Assert.That(propRace, Is.Not.Null, "No se ha encontrado la propiedad Race en la clase Participation.");
            bool raceRequired = propRace.GetCustomAttributes(typeof(RequiredAttribute), true).Any();
            Assert.That(raceRequired, Is.True, "La propiedad Race de Participation debe estar anotada con [Required].");
        }
    }
}
