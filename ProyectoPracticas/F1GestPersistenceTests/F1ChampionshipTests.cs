using System.Linq;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    public class F1ChampionshipTests : BaseTest
    {
        [Test]
        public void StoresInitialData()
        {
            F1Championship championship = TestData.CreateChampionship();
            dal.Insert(championship);
            dal.Commit();

            F1Championship fromDB = NewDalForVerification().GetAll<F1Championship>()
                .FirstOrDefault(c => c.Year == TestData.EXPECTED_CHAMPIONSHIP_YEAR);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos ningún F1Championship con Year = " + TestData.EXPECTED_CHAMPIONSHIP_YEAR + ". El campeonato no se ha almacenado correctamente.");
            Assert.That(fromDB.Regulation, Is.EqualTo(TestData.EXPECTED_CHAMPIONSHIP_REGULATION),
                "La propiedad Regulation de F1Championship no se ha almacenado correctamente.");
            Assert.That(fromDB.Year, Is.EqualTo(TestData.EXPECTED_CHAMPIONSHIP_YEAR),
                "La propiedad Year (clave primaria) de F1Championship no se ha almacenado correctamente.");
            Assert.That(fromDB.Races, Is.Not.Null,
                "La colección Races de F1Championship no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Races, Is.Empty,
                "La colección Races de F1Championship debería estar vacía porque no se ha asociado ninguna carrera.");
        }

        [Test]
        public void StoresDataWithRelations()
        {
            F1Championship championship = TestData.CreateChampionship();
            dal.Insert(championship);
            dal.Commit();

            Circuit circuit = TestData.CreateCircuit();
            dal.Insert(circuit);
            dal.Commit();

            Race race = TestData.CreateRace(championship, circuit);
            dal.Insert(race);
            dal.Commit();

            F1Championship fromDB = NewDalForVerification().GetAll<F1Championship>()
                .FirstOrDefault(c => c.Year == TestData.EXPECTED_CHAMPIONSHIP_YEAR);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos el F1Championship insertado.");
            Assert.That(fromDB.Races, Is.Not.Null,
                "La colección Races de F1Championship no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Races.Any(r => r.Id == race.Id), Is.True,
                "La relación bidireccional F1Championship-Race no se ha almacenado correctamente: la carrera insertada no aparece en la colección Races del campeonato recuperado.");
        }

        [Test]
        public void YearPropertyHasKeyAndNotDatabaseGenerated()
        {
            var prop = typeof(F1Championship).GetProperty("Year");
            Assert.That(prop, Is.Not.Null, "No se ha encontrado la propiedad Year en la clase F1Championship.");
            bool hasKey = prop.GetCustomAttributes(typeof(KeyAttribute), true).Any();
            Assert.That(hasKey, Is.True, "La propiedad Year de F1Championship debe estar anotada con [Key].");

            var dbAttr = prop.GetCustomAttributes(typeof(DatabaseGeneratedAttribute), true)
                .Cast<DatabaseGeneratedAttribute>().FirstOrDefault();
            Assert.That(dbAttr, Is.Not.Null, "La propiedad Year de F1Championship debe tener DatabaseGeneratedAttribute con DatabaseGeneratedOption.None.");
            Assert.That(dbAttr.DatabaseGeneratedOption, Is.EqualTo(DatabaseGeneratedOption.None),
                "La propiedad Year de F1Championship debe estar marcada como DatabaseGeneratedOption.None.");
        }
    }
}
