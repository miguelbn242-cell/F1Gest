using System.Linq;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    public class CircuitTests : BaseTest
    {
        [Test]
        public void StoresInitialData()
        {
            Circuit circuit = TestData.CreateCircuit();
            dal.Insert(circuit);
            dal.Commit();

            Circuit fromDB = NewDalForVerification().GetAll<Circuit>()
                .FirstOrDefault(c => c.Name == TestData.EXPECTED_CIRCUIT_NAME);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos ningún Circuit con Name = \"" + TestData.EXPECTED_CIRCUIT_NAME + "\". El circuito no se ha almacenado correctamente.");
            Assert.That(fromDB.Country, Is.EqualTo(TestData.EXPECTED_CIRCUIT_COUNTRY),
                "La propiedad Country de Circuit no se ha almacenado correctamente.");
            Assert.That(fromDB.Kms, Is.EqualTo(TestData.EXPECTED_CIRCUIT_KMS),
                "La propiedad Kms de Circuit no se ha almacenado correctamente.");
            Assert.That(fromDB.Name, Is.EqualTo(TestData.EXPECTED_CIRCUIT_NAME),
                "La propiedad Name (clave primaria) de Circuit no se ha almacenado correctamente.");
            Assert.That(fromDB.Races, Is.Not.Null,
                "La colección Races de Circuit no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Races, Is.Empty,
                "La colección Races de Circuit debería estar vacía porque no se ha asociado ninguna carrera.");
        }

        [Test]
        public void StoresDataWithRelations()
        {
            Circuit circuit = TestData.CreateCircuit();
            dal.Insert(circuit);
            dal.Commit();

            F1Championship championship = TestData.CreateChampionship();
            dal.Insert(championship);
            dal.Commit();

            Race race = TestData.CreateRace(championship, circuit);
            dal.Insert(race);
            dal.Commit();

            Circuit fromDB = NewDalForVerification().GetAll<Circuit>()
                .FirstOrDefault(c => c.Name == TestData.EXPECTED_CIRCUIT_NAME);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos el Circuit insertado.");
            Assert.That(fromDB.Races, Is.Not.Null,
                "La colección Races de Circuit no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Races.Any(r => r.Id == race.Id), Is.True,
                "La relación bidireccional Circuit-Race no se ha almacenado correctamente: la carrera insertada no aparece en la colección Races del circuito recuperado.");
        }

        [Test]
        public void NamePropertyHasKeyAttribute()
        {
            var prop = typeof(Circuit).GetProperty("Name");
            Assert.That(prop, Is.Not.Null, "No se ha encontrado la propiedad Name en la clase Circuit.");
            bool hasKey = prop.GetCustomAttributes(typeof(KeyAttribute), true).Any();
            Assert.That(hasKey, Is.True, "La propiedad Name de Circuit debe estar anotada con [Key].");
        }
    }
}
