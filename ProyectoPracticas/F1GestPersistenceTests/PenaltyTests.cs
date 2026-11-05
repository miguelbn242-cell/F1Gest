using System.Linq;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    public class PenaltyTests : BaseTest
    {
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

        private Participation InsertParticipation(Race race)
        {
            Driver driver = TestData.CreateDriver();
            dal.Insert(driver);
            Team team = TestData.CreateTeam();
            dal.Insert(team);
            dal.Commit();

            Contract contract = TestData.CreateContract(driver, team);
            dal.Insert(contract);
            dal.Commit();

            Participation participation = TestData.CreateParticipation(contract, race);
            dal.Insert(participation);
            dal.Commit();
            return participation;
        }

        private Noted InsertNoted(Race race, Participation participation)
        {
            Noted noted = TestData.CreateNoted(race);
            noted.AddParticipant(participation);
            dal.Insert(noted);
            dal.Commit();
            return noted;
        }

        [Test]
        public void StoresInitialData()
        {
            Race race = InsertRace();
            Participation participation = InsertParticipation(race);
            Noted noted = InsertNoted(race, participation);

            Penalty penalty = TestData.CreatePenalty(noted, participation);
            dal.Insert(penalty);
            dal.Commit();

            Penalty fromDB = NewDalForVerification().GetAll<Penalty>()
                .FirstOrDefault(p => p.Id == penalty.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos ningún Penalty con Id = " + penalty.Id + ". La penalización no se ha almacenado correctamente.");
            Assert.That(fromDB.Application, Is.EqualTo(TestData.EXPECTED_PENALTY_APPLICATION),
                "La propiedad Application de Penalty no se ha almacenado correctamente.");
            Assert.That(fromDB.Type, Is.EqualTo(TestData.EXPECTED_PENALTY_TYPE),
                "La propiedad Type de Penalty no se ha almacenado correctamente.");
            Assert.That(fromDB.ServedDuringRace, Is.False,
                "La propiedad ServedDuringRace de Penalty debería ser false recién creada la sanción, hasta que no se cumpla no se sabe si fue en carrera.");
            Assert.That(fromDB.NotedEvent, Is.Not.Null,
                "La referencia NotedEvent de Penalty no se ha almacenado correctamente (es null).");
            Assert.That(fromDB.NotedEvent.Id, Is.EqualTo(noted.Id),
                "La referencia NotedEvent de Penalty no apunta al evento anotado esperado.");
            Assert.That(fromDB.Participation, Is.Not.Null,
                "La referencia Participation de Penalty no se ha almacenado correctamente (es null).");
            Assert.That(fromDB.Participation.Id, Is.EqualTo(participation.Id),
                "La referencia Participation de Penalty no apunta a la participación esperada.");
        }

        [Test]
        public void StoresDataWithRelations()
        {
            Race race = InsertRace();
            Participation participation = InsertParticipation(race);
            Noted noted = InsertNoted(race, participation);

            Penalty penalty = TestData.CreatePenalty(noted, participation);
            dal.Insert(penalty);
            dal.Commit();

            Penalty fromDB = NewDalForVerification().GetAll<Penalty>()
                .FirstOrDefault(p => p.Id == penalty.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos el Penalty insertado.");

            Participation participationFromDB = NewDalForVerification().GetAll<Participation>()
                .FirstOrDefault(p => p.Id == participation.Id);
            Assert.That(participationFromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos la Participation asociada a la penalización.");
            Assert.That(participationFromDB.Penalties, Is.Not.Null,
                "La colección Penalties de Participation no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(participationFromDB.Penalties.Any(p => p.Id == penalty.Id), Is.True,
                "La relación bidireccional Participation-Penalty no se ha almacenado correctamente: la penalización insertada no aparece en la colección Penalties de la participación recuperada.");

            Noted notedFromDB = NewDalForVerification().GetAll<Noted>()
                .FirstOrDefault(n => n.Id == noted.Id);
            Assert.That(notedFromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos el Noted asociado a la penalización.");
            Assert.That(notedFromDB.Penalty, Is.Not.Null,
                "La relación bidireccional Noted-Penalty no se ha almacenado correctamente: la propiedad Penalty del evento anotado recuperado es null.");
            Assert.That(notedFromDB.Penalty.Id, Is.EqualTo(penalty.Id),
                "La referencia Penalty del Noted recuperado no apunta a la penalización esperada.");
        }

        [Test]
        public void NotedEventAndParticipationAreRequiredInPenalty()
        {
            var propNoted = typeof(Penalty).GetProperty("NotedEvent");
            Assert.That(propNoted, Is.Not.Null, "No se ha encontrado la propiedad NotedEvent en la clase Penalty.");
            bool notedRequired = propNoted.GetCustomAttributes(typeof(RequiredAttribute), true).Any();
            Assert.That(notedRequired, Is.True, "La propiedad NotedEvent de Penalty debe estar anotada con [Required].");

            var propParticipation = typeof(Penalty).GetProperty("Participation");
            Assert.That(propParticipation, Is.Not.Null, "No se ha encontrado la propiedad Participation en la clase Penalty.");
            bool participationRequired = propParticipation.GetCustomAttributes(typeof(RequiredAttribute), true).Any();
            Assert.That(participationRequired, Is.True, "La propiedad Participation de Penalty debe estar anotada con [Required].");
        }
    }
}
