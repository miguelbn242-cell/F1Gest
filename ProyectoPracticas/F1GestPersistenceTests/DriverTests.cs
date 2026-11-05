using System.Linq;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    public class DriverTests : BaseTest
    {
        [Test]
        public void StoresInitialData()
        {
            Driver driver = TestData.CreateDriver();
            dal.Insert(driver);
            dal.Commit();

            Driver fromDB = NewDalForVerification().GetAll<Driver>()
                .FirstOrDefault(d => d.Code == TestData.EXPECTED_DRIVER_CODE);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos ningún Driver con Code = \"" + TestData.EXPECTED_DRIVER_CODE + "\". El piloto no se ha almacenado correctamente.");
            Assert.That(fromDB.Code, Is.EqualTo(TestData.EXPECTED_DRIVER_CODE),
                "La propiedad Code (clave primaria) de Driver no se ha almacenado correctamente.");
            Assert.That(fromDB.Name, Is.EqualTo(TestData.EXPECTED_DRIVER_NAME),
                "La propiedad Name de Driver no se ha almacenado correctamente.");
            Assert.That(fromDB.Nationality, Is.EqualTo(TestData.EXPECTED_DRIVER_NATIONALITY),
                "La propiedad Nationality de Driver no se ha almacenado correctamente.");
            Assert.That(fromDB.Number, Is.EqualTo(TestData.EXPECTED_DRIVER_NUMBER),
                "La propiedad Number de Driver no se ha almacenado correctamente.");
            Assert.That(fromDB.Contracts, Is.Not.Null,
                "La colección Contracts de Driver no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Contracts, Is.Empty,
                "La colección Contracts de Driver debería estar vacía porque no se ha asociado ningún contrato.");
        }

        [Test]
        public void StoresDataWithRelations()
        {
            Driver driver = TestData.CreateDriver();
            dal.Insert(driver);
            dal.Commit();

            Team team = TestData.CreateTeam();
            dal.Insert(team);
            dal.Commit();

            Contract contract = TestData.CreateContract(driver, team);
            dal.Insert(contract);
            dal.Commit();

            Driver fromDB = NewDalForVerification().GetAll<Driver>()
                .FirstOrDefault(d => d.Code == TestData.EXPECTED_DRIVER_CODE);

            Assert.That(fromDB, Is.Not.Null,
                "No se ha encontrado en la base de datos el Driver insertado.");
            Assert.That(fromDB.Contracts, Is.Not.Null,
                "La colección Contracts de Driver no se ha inicializado al recuperarla de la base de datos.");
            Assert.That(fromDB.Contracts.Any(c => c.Id == contract.Id), Is.True,
                "La relación bidireccional Driver-Contract no se ha almacenado correctamente: el contrato insertado no aparece en la colección Contracts del piloto recuperado.");
        }

        [Test]
        public void CodePropertyHasKeyAttribute()
        {
            var prop = typeof(Driver).GetProperty("Code");
            Assert.That(prop, Is.Not.Null, "No se ha encontrado la propiedad Code en la clase Driver.");
            bool hasKey = prop.GetCustomAttributes(typeof(KeyAttribute), true).Any();
            Assert.That(hasKey, Is.True, "La propiedad Code de Driver debe estar anotada con [Key].");
        }
    }
}
