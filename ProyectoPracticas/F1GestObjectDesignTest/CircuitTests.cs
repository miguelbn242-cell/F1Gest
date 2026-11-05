using System;
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestObjectDesignTest
{
    // Pruebas de los constructores y propiedades de Circuit.
    public class CircuitTests
    {
        private const string Country = "España";
        private const double Kms = 4.627;
        private const string Name = "Catalunya";

        [Test]
        public void DefaultConstructor_InitializesEmptyRaces()
        {
            Circuit circuit = new Circuit();

            Assert.That(circuit.Races, Is.Not.Null, "Races collection not initialized. Patch the problem adding: Races = new List<Race>(); in the constructor without parameters.");
            Assert.That(circuit.Races, Is.Empty, "Races should be empty after construction.");
        }

        [Test]
        public void Constructor_SetsCountryKmsAndName()
        {
            Circuit circuit = new Circuit(Country, Kms, Name);

            Assert.That(circuit.Country, Is.EqualTo(Country), "Country not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(circuit.Kms, Is.EqualTo(Kms), "Kms not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(circuit.Name, Is.EqualTo(Name), "Name not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
        }

        [Test]
        public void Constructor_InitializesEmptyRaces()
        {
            Circuit circuit = new Circuit(Country, Kms, Name);

            Assert.That(circuit.Races, Is.Not.Null, "Races collection not initialized. Patch the problem adding: Races = new List<Race>(); to the constructor with parameters.");
            Assert.That(circuit.Races, Is.Empty, "Races should be empty after construction.");
        }

        [Test]
        public void Country_CanBeSetAndRetrieved()
        {
            Circuit circuit = new Circuit(Country, Kms, Name);

            circuit.Country = "Italia";

            Assert.That(circuit.Country, Is.EqualTo("Italia"), "Country property does not return the value assigned through its setter.");
        }

        [Test]
        public void Kms_CanBeSetAndRetrieved()
        {
            Circuit circuit = new Circuit(Country, Kms, Name);

            circuit.Kms = 5.793;

            Assert.That(circuit.Kms, Is.EqualTo(5.793), "Kms property does not return the value assigned through its setter.");
        }

        [Test]
        public void Name_CanBeSetAndRetrieved()
        {
            Circuit circuit = new Circuit(Country, Kms, Name);

            circuit.Name = "Monza";

            Assert.That(circuit.Name, Is.EqualTo("Monza"), "Name property does not return the value assigned through its setter.");
        }

        [Test]
        public void Races_CanBeAssignedDirectly()
        {
            Circuit circuit = new Circuit(Country, Kms, Name);
            F1Championship championship = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            Race race = new Race(new DateTime(2026, 3, 8), 58, championship, circuit);

            circuit.Races = new List<Race> { race };

            Assert.That(circuit.Races, Has.Count.EqualTo(1), "Races collection should contain exactly the race that was assigned to it.");
            Assert.That(circuit.Races.First(), Is.SameAs(race), "Races collection does not contain the same race instance that was assigned to it.");
        }
    }
}
