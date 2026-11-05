using System.Linq;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    public class TeamTests : BaseTest
    {
        [Test]
        public void StoresInitialData()
        {
            Team team = TestData.CreateTeam();
            dal.Insert(team);
            dal.Commit();

            Team fromDB = NewDalForVerification().GetAll<Team>()
                .FirstOrDefault(t => t.Name == TestData.EXPECTED_TEAM_NAME);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos ningún Team con Name = \"" + TestData.EXPECTED_TEAM_NAME + "\". El equipo no se ha almacenado correctamente.");
            Assert.That(fromDB.Headquarter, Is.EqualTo(TestData.EXPECTED_TEAM_HEADQUARTER),
                "La propiedad Headquarter de Team no se ha almacenado correctamente.");
            Assert.That(fromDB.Name, Is.EqualTo(TestData.EXPECTED_TEAM_NAME),
                "La propiedad Name (clave primaria) de Team no se ha almacenado correctamente.");
            Assert.That(fromDB.TeamPrincipal, Is.EqualTo(TestData.EXPECTED_TEAM_PRINCIPAL),
                "La propiedad TeamPrincipal de Team no se ha almacenado correctamente.");
            Assert.That(fromDB.Contracts, Is.Not.Null,
                "La colección Contracts de Team no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Contracts, Is.Empty,
                "La colección Contracts de Team debería estar vacía porque no se ha asociado ningún contrato.");
        }

        [Test]
        public void StoresDataWithRelations()
        {
            Team team = TestData.CreateTeam();
            dal.Insert(team);
            dal.Commit();

            Driver driver = TestData.CreateDriver();
            dal.Insert(driver);
            dal.Commit();

            Contract contract = TestData.CreateContract(driver, team);
            dal.Insert(contract);
            dal.Commit();

            Team fromDB = NewDalForVerification().GetAll<Team>()
                .FirstOrDefault(t => t.Name == TestData.EXPECTED_TEAM_NAME);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos el Team insertado.");
            Assert.That(fromDB.Contracts, Is.Not.Null,
                "La colección Contracts de Team no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Contracts.Any(c => c.Id == contract.Id), Is.True,
                "La relación bidireccional Team-Contract no se ha almacenado correctamente: el contrato insertado no aparece en la colección Contracts del equipo recuperado.");
        }

        [Test]
        public void NamePropertyHasKeyAttribute()
        {
            var prop = typeof(Team).GetProperty("Name");
            Assert.That(prop, Is.Not.Null, "No se ha encontrado la propiedad Name en la clase Team.");
            bool hasKey = prop.GetCustomAttributes(typeof(KeyAttribute), true).Any();
            Assert.That(hasKey, Is.True, "La propiedad Name de Team debe estar anotada con [Key].");
        }
    }
}
