using System;
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestObjectDesignTest
{
    // Pruebas de los constructores y propiedades de Driver.
    public class DriverTests
    {
        private const string Code = "VER";
        private const string Name = "Max Verstappen";
        private const string Nationality = "Holandés";
        private const int Number = 3;

        [Test]
        public void DefaultConstructor_InitializesEmptyContracts()
        {
            Driver driver = new Driver();

            Assert.That(driver.Contracts, Is.Not.Null, "Contracts collection not initialized. Patch the problem adding: Contracts = new List<Contract>(); in the constructor without parameters.");
            Assert.That(driver.Contracts, Is.Empty, "Contracts should be empty after construction.");
        }

        [Test]
        public void Constructor_SetsCodeNameNationalityAndNumber()
        {
            Driver driver = new Driver(Code, Name, Nationality, Number);

            Assert.That(driver.Code, Is.EqualTo(Code), "Code not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(driver.Name, Is.EqualTo(Name), "Name not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(driver.Nationality, Is.EqualTo(Nationality), "Nationality not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(driver.Number, Is.EqualTo(Number), "Number not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
        }

        [Test]
        public void Constructor_InitializesEmptyContracts()
        {
            Driver driver = new Driver(Code, Name, Nationality, Number);

            Assert.That(driver.Contracts, Is.Not.Null, "Contracts collection not initialized. Patch the problem adding: Contracts = new List<Contract>(); to the constructor with parameters.");
            Assert.That(driver.Contracts, Is.Empty, "Contracts should be empty after construction.");
        }

        [Test]
        public void Code_CanBeSetAndRetrieved()
        {
            Driver driver = new Driver(Code, Name, Nationality, Number);

            driver.Code = "HAM";

            Assert.That(driver.Code, Is.EqualTo("HAM"), "Code property does not return the value assigned through its setter.");
        }

        [Test]
        public void Name_CanBeSetAndRetrieved()
        {
            Driver driver = new Driver(Code, Name, Nationality, Number);

            driver.Name = "Lewis Hamilton";

            Assert.That(driver.Name, Is.EqualTo("Lewis Hamilton"), "Name property does not return the value assigned through its setter.");
        }

        [Test]
        public void Nationality_CanBeSetAndRetrieved()
        {
            Driver driver = new Driver(Code, Name, Nationality, Number);

            driver.Nationality = "Británico";

            Assert.That(driver.Nationality, Is.EqualTo("Británico"), "Nationality property does not return the value assigned through its setter.");
        }

        [Test]
        public void Number_CanBeSetAndRetrieved()
        {
            Driver driver = new Driver(Code, Name, Nationality, Number);

            driver.Number = 44;

            Assert.That(driver.Number, Is.EqualTo(44), "Number property does not return the value assigned through its setter.");
        }

        [Test]
        public void Contracts_CanBeAssignedDirectly()
        {
            Driver driver = new Driver(Code, Name, Nationality, Number);
            Team team = new Team("Austria", "Red Bull Racing", "Laurent Mekies");
            Contract contract = new Contract(DateTime.Today.AddYears(1), DriverRole.Main, DateTime.Today.AddYears(-1), driver, team);

            driver.Contracts = new List<Contract> { contract };

            Assert.That(driver.Contracts, Has.Count.EqualTo(1), "Contracts collection should contain exactly the contract that was assigned to it.");
            Assert.That(driver.Contracts.First(), Is.SameAs(contract), "Contracts collection does not contain the same contract instance that was assigned to it.");
        }
    }
}
