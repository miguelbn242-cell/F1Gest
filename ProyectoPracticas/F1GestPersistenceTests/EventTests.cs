using System.Linq;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    public class EventTests : BaseTest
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

        [Test]
        public void StoresInitialData()
        {
            Race race = InsertRace();

            Event ev = TestData.CreateEvent(race);
            dal.Insert(ev);
            dal.Commit();

            Event fromDB = NewDalForVerification().GetAll<Event>()
                .FirstOrDefault(e => e.Id == ev.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos ningún Event con Id = " + ev.Id + ". El evento no se ha almacenado correctamente.");
            Assert.That(fromDB.Description, Is.EqualTo(TestData.EXPECTED_EVENT_DESCRIPTION),
                "La propiedad Description de Event no se ha almacenado correctamente.");
            Assert.That(fromDB.Lap, Is.EqualTo(TestData.EXPECTED_EVENT_LAP),
                "La propiedad Lap de Event no se ha almacenado correctamente.");
            Assert.That(fromDB.TimeStamp, Is.EqualTo(TestData.EXPECTED_EVENT_TIMESTAMP),
                "La propiedad TimeStamp de Event no se ha almacenado correctamente.");
            Assert.That(fromDB.Race, Is.Not.Null,
                "La referencia Race de Event no se ha almacenado correctamente (es null).");
            Assert.That(fromDB.Race.Id, Is.EqualTo(race.Id),
                "La referencia Race de Event no apunta a la carrera esperada.");
            Assert.That(fromDB.InvolvedParticipants, Is.Not.Null,
                "La colección InvolvedParticipants de Event no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.InvolvedParticipants, Is.Empty,
                "La colección InvolvedParticipants de Event debería estar vacía porque no se ha asociado ninguna participación.");
        }

        [Test]
        public void StoresDataWithRelations()
        {
            Race race = InsertRace();
            Participation participation = InsertParticipation(race);

            Event ev = TestData.CreateEvent(race);
            ev.AddParticipant(participation);
            dal.Insert(ev);
            dal.Commit();

            Event fromDB = NewDalForVerification().GetAll<Event>()
                .FirstOrDefault(e => e.Id == ev.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos el Event insertado.");
            Assert.That(fromDB.InvolvedParticipants, Is.Not.Null,
                "La colección InvolvedParticipants de Event no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.InvolvedParticipants.Any(p => p.Id == participation.Id), Is.True,
                "La relación muchos a muchos Event-Participation no se ha almacenado correctamente: la participación insertada no aparece en la colección InvolvedParticipants del evento recuperado.");
        }

        [Test]
        public void RaceIsRequiredInEvent()
        {
            var prop = typeof(Event).GetProperty("Race");
            Assert.That(prop, Is.Not.Null, "No se ha encontrado la propiedad Race en la clase Event.");
            bool required = prop.GetCustomAttributes(typeof(RequiredAttribute), true).Any();
            Assert.That(required, Is.True, "La propiedad Race de Event debe estar anotada con [Required].");
        }
    }
}
