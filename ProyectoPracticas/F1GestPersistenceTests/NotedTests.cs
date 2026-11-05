using System.Linq;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    public class NotedTests : BaseTest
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

            Noted noted = TestData.CreateNoted(race);
            dal.Insert(noted);
            dal.Commit();

            Noted fromDB = NewDalForVerification().GetAll<Noted>()
                .FirstOrDefault(n => n.Id == noted.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos ningún Noted con Id = " + noted.Id + ". El evento anotado no se ha almacenado correctamente.");
            Assert.That(fromDB.Description, Is.EqualTo(TestData.EXPECTED_NOTED_DESCRIPTION),
                "La propiedad Description (heredada de Event) de Noted no se ha almacenado correctamente.");
            Assert.That(fromDB.Lap, Is.EqualTo(TestData.EXPECTED_NOTED_LAP),
                "La propiedad Lap (heredada de Event) de Noted no se ha almacenado correctamente.");
            Assert.That(fromDB.TimeStamp, Is.EqualTo(TestData.EXPECTED_NOTED_TIMESTAMP),
                "La propiedad TimeStamp (heredada de Event) de Noted no se ha almacenado correctamente.");
            Assert.That(fromDB.Race, Is.Not.Null,
                "La referencia Race (heredada de Event) de Noted no se ha almacenado correctamente (es null).");
            Assert.That(fromDB.Race.Id, Is.EqualTo(race.Id),
                "La referencia Race de Noted no apunta a la carrera esperada.");
            Assert.That(fromDB.IncidentType, Is.EqualTo(TestData.EXPECTED_NOTED_INCIDENTTYPE),
                "La propiedad IncidentType de Noted no se ha almacenado correctamente.");
            Assert.That(fromDB.Investigated, Is.EqualTo(UnderInvestigation.None),
                "La propiedad Investigated de Noted debería ser UnderInvestigation.None recién creado el evento (todavía no ha sido revisado por los comisarios).");
            Assert.That(fromDB.Penalty, Is.Null,
                "La referencia Penalty de Noted debería ser null porque todavía no se ha asociado ninguna sanción.");
        }

        [Test]
        public void StoresDataWithRelations()
        {
            Race race = InsertRace();
            Participation participation = InsertParticipation(race);

            Noted noted = TestData.CreateNoted(race);
            noted.AddParticipant(participation);
            noted.Investigated = UnderInvestigation.Yes;
            dal.Insert(noted);
            dal.Commit();

            Penalty penalty = TestData.CreatePenalty(noted, participation);
            dal.Insert(penalty);
            dal.Commit();

            Noted fromDB = NewDalForVerification().GetAll<Noted>()
                .FirstOrDefault(n => n.Id == noted.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos el Noted insertado.");
            Assert.That(fromDB.Investigated, Is.EqualTo(UnderInvestigation.Yes),
                "La propiedad Investigated de Noted no se ha actualizado/almacenado correctamente.");
            Assert.That(fromDB.InvolvedParticipants, Is.Not.Null,
                "La colección InvolvedParticipants (heredada de Event) de Noted no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.InvolvedParticipants.Any(p => p.Id == participation.Id), Is.True,
                "La relación muchos a muchos Noted-Participation no se ha almacenado correctamente: la participación insertada no aparece en InvolvedParticipants.");
            Assert.That(fromDB.Penalty, Is.Not.Null,
                "La relación Noted-Penalty no se ha almacenado correctamente: la propiedad Penalty es null tras asociar una sanción.");
            Assert.That(fromDB.Penalty.Id, Is.EqualTo(penalty.Id),
                "La referencia Penalty de Noted no apunta a la sanción esperada.");
        }
    }
}
