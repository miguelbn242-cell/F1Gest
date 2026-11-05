using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestObjectDesignTest
{
    // Pruebas de los constructores y propiedades de F1Championship.
    // El método AddRace() queda fuera de estas pruebas de diseño de objetos.
    public class F1ChampionshipTests
    {
        private const string Regulation = "https://www.fia.com/regulation/category/110";
        private const int Year = 2026;

        [Test]
        public void DefaultConstructor_InitializesEmptyRaces()
        {
            F1Championship championship = new F1Championship();

            Assert.That(championship.Races, Is.Not.Null, "Races collection not initialized. Patch the problem adding: Races = new List<Race>(); in the constructor without parameters.");
            Assert.That(championship.Races, Is.Empty, "Races should be empty after construction.");
        }

        [Test]
        public void Constructor_SetsRegulationAndYear()
        {
            F1Championship championship = new F1Championship(Regulation, Year);

            Assert.That(championship.Regulation, Is.EqualTo(Regulation), "Regulation not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(championship.Year, Is.EqualTo(Year), "Year not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
        }

        [Test]
        public void Constructor_InitializesEmptyRaces()
        {
            F1Championship championship = new F1Championship(Regulation, Year);

            Assert.That(championship.Races, Is.Not.Null, "Races collection not initialized. Patch the problem adding: Races = new List<Race>(); to the constructor with parameters.");
            Assert.That(championship.Races, Is.Empty, "Races should be empty after construction.");
        }

        [Test]
        public void Regulation_CanBeSetAndRetrieved()
        {
            F1Championship championship = new F1Championship(Regulation, Year);

            championship.Regulation = "https://www.fia.com/regulation/category/111";

            Assert.That(championship.Regulation, Is.EqualTo("https://www.fia.com/regulation/category/111"), "Regulation property does not return the value assigned through its setter.");
        }

        [Test]
        public void Year_CanBeSetAndRetrieved()
        {
            F1Championship championship = new F1Championship(Regulation, Year);

            championship.Year = 2027;

            Assert.That(championship.Year, Is.EqualTo(2027), "Year property does not return the value assigned through its setter.");
        }

        [Test]
        public void Races_CanBeAssignedDirectly()
        {
            F1Championship championship = new F1Championship(Regulation, Year);
            Circuit circuit = new Circuit("España", 4.627, "Catalunya");
            Race race = new Race(new System.DateTime(2026, 3, 8), 58, championship, circuit);

            championship.Races = new List<Race> { race };

            Assert.That(championship.Races, Has.Count.EqualTo(1), "Races collection should contain exactly the race that was assigned to it.");
            Assert.That(championship.Races.First(), Is.SameAs(race), "Races collection does not contain the same race instance that was assigned to it.");
        }
    }
}
