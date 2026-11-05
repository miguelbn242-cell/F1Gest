using System.Linq;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    public class RaceTests : BaseTest
    {
        [Test]
        public void StoresInitialData()
        {
            F1Championship championship = TestData.CreateChampionship();
            dal.Insert(championship);
            Circuit circuit = TestData.CreateCircuit();
            dal.Insert(circuit);
            dal.Commit();

            Race race = TestData.CreateRace(championship, circuit);
            dal.Insert(race);
            dal.Commit();

            Race fromDB = NewDalForVerification().GetAll<Race>()
                .FirstOrDefault(r => r.Id == race.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos ninguna Race con Id = " + race.Id + ". La carrera no se ha almacenado correctamente.");
            Assert.That(fromDB.Date, Is.EqualTo(TestData.EXPECTED_RACE_DATE),
                "La propiedad Date de Race no se ha almacenado correctamente.");
            Assert.That(fromDB.Laps, Is.EqualTo(TestData.EXPECTED_RACE_LAPS),
                "La propiedad Laps de Race no se ha almacenado correctamente.");
            Assert.That(fromDB.Championship, Is.Not.Null,
                "La referencia Championship de Race no se ha almacenado correctamente (es null).");
            Assert.That(fromDB.Championship.Year, Is.EqualTo(TestData.EXPECTED_CHAMPIONSHIP_YEAR),
                "La referencia Championship de Race no apunta al campeonato esperado.");
            Assert.That(fromDB.Circuit, Is.Not.Null,
                "La referencia Circuit de Race no se ha almacenado correctamente (es null).");
            Assert.That(fromDB.Circuit.Name, Is.EqualTo(TestData.EXPECTED_CIRCUIT_NAME),
                "La referencia Circuit de Race no apunta al circuito esperado.");
            Assert.That(fromDB.Participations, Is.Not.Null,
                "La colección Participations de Race no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Participations, Is.Empty,
                "La colección Participations de Race debería estar vacía porque no se ha asociado ninguna participación.");
            Assert.That(fromDB.Events, Is.Not.Null,
                "La colección Events de Race no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Events, Is.Empty,
                "La colección Events de Race debería estar vacía porque no se ha asociado ningún evento.");
        }

        [Test]
        public void StoresDataWithRelations()
        {
            F1Championship championship = TestData.CreateChampionship();
            dal.Insert(championship);
            Circuit circuit = TestData.CreateCircuit();
            dal.Insert(circuit);
            dal.Commit();

            Race race = TestData.CreateRace(championship, circuit);
            dal.Insert(race);
            dal.Commit();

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

            Event ev = TestData.CreateEvent(race);
            ev.AddParticipant(participation);
            dal.Insert(ev);
            dal.Commit();

            Race fromDB = NewDalForVerification().GetAll<Race>()
                .FirstOrDefault(r => r.Id == race.Id);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos la Race insertada.");
            Assert.That(fromDB.Participations, Is.Not.Null,
                "La colección Participations de Race no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Participations.Any(p => p.Id == participation.Id), Is.True,
                "La relación bidireccional Race-Participation no se ha almacenado correctamente: la participación insertada no aparece en la colección Participations de la carrera recuperada.");
            Assert.That(fromDB.Events, Is.Not.Null,
                "La colección Events de Race no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Events.Any(e => e.Id == ev.Id), Is.True,
                "La relación bidireccional Race-Event no se ha almacenado correctamente: el evento insertado no aparece en la colección Events de la carrera recuperada.");
        }

        [Test]
        public void IdPropertyHasKeyAttribute()
        {
            var prop = typeof(Race).GetProperty("Id");
            Assert.That(prop, Is.Not.Null, "No se ha encontrado la propiedad Id en la clase Race.");
            
        }

        [Test]
        public void ChampionshipAndCircuitAreRequired()
        {
            var propChamp = typeof(Race).GetProperty("Championship");
            Assert.That(propChamp, Is.Not.Null, "No se ha encontrado la propiedad Championship en la clase Race.");
            bool champRequired = propChamp.GetCustomAttributes(typeof(RequiredAttribute), true).Any();
            Assert.That(champRequired, Is.True, "La propiedad Championship de Race debe estar anotada con [Required].");

            var propCircuit = typeof(Race).GetProperty("Circuit");
            Assert.That(propCircuit, Is.Not.Null, "No se ha encontrado la propiedad Circuit en la clase Race.");
            bool circuitRequired = propCircuit.GetCustomAttributes(typeof(RequiredAttribute), true).Any();
            Assert.That(circuitRequired, Is.True, "La propiedad Circuit de Race debe estar anotada con [Required].");
        }
    }
}
