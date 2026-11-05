using System;
using System.Collections.Generic;
using System.Linq;
using F1Gest.Entities;
using NUnit.Framework;

namespace F1GestObjectDesignTest
{
    // Pruebas de los constructores y propiedades de Team.
    // El método CurrentContracts() queda fuera de estas pruebas de diseño de objetos.
    public class TeamTests
    {
        private const string Headquarter = "Austria";
        private const string Name = "Red Bull Racing";
        private const string TeamPrincipal = "Laurent Mekies";

        [Test]
        public void DefaultConstructor_InitializesEmptyContracts()
        {
            Team team = new Team();

            Assert.That(team.Contracts, Is.Not.Null, "Contracts collection not initialized. Patch the problem adding: Contracts = new List<Contract>(); in the constructor without parameters.");
            Assert.That(team.Contracts, Is.Empty, "Contracts should be empty after construction.");
        }

        [Test]
        public void Constructor_SetsHeadquarterNameAndTeamPrincipal()
        {
            Team team = new Team(Headquarter, Name, TeamPrincipal);

            Assert.That(team.Headquarter, Is.EqualTo(Headquarter), "Headquarter not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(team.Name, Is.EqualTo(Name), "Name not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
            Assert.That(team.TeamPrincipal, Is.EqualTo(TeamPrincipal), "TeamPrincipal not properly initialized. Please check whether you have correctly assigned the parameter in the constructor.");
        }

        [Test]
        public void Constructor_InitializesEmptyContracts()
        {
            Team team = new Team(Headquarter, Name, TeamPrincipal);

            Assert.That(team.Contracts, Is.Not.Null, "Contracts collection not initialized. Patch the problem adding: Contracts = new List<Contract>(); to the constructor with parameters.");
            Assert.That(team.Contracts, Is.Empty, "Contracts should be empty after construction.");
        }

        [Test]
        public void Headquarter_CanBeSetAndRetrieved()
        {
            Team team = new Team(Headquarter, Name, TeamPrincipal);

            team.Headquarter = "Reino Unido";

            Assert.That(team.Headquarter, Is.EqualTo("Reino Unido"), "Headquarter property does not return the value assigned through its setter.");
        }

        [Test]
        public void Name_CanBeSetAndRetrieved()
        {
            Team team = new Team(Headquarter, Name, TeamPrincipal);

            team.Name = "Mercedes";

            Assert.That(team.Name, Is.EqualTo("Mercedes"), "Name property does not return the value assigned through its setter.");
        }

        [Test]
        public void TeamPrincipal_CanBeSetAndRetrieved()
        {
            Team team = new Team(Headquarter, Name, TeamPrincipal);

            team.TeamPrincipal = "Toto Wolff";

            Assert.That(team.TeamPrincipal, Is.EqualTo("Toto Wolff"), "TeamPrincipal property does not return the value assigned through its setter.");
        }

        [Test]
        public void Contracts_CanBeAssignedDirectly()
        {
            Team team = new Team(Headquarter, Name, TeamPrincipal);
            Driver driver = new Driver("VER", "Max Verstappen", "Holandés", 3);
            Contract contract = new Contract(DateTime.Today.AddYears(1), DriverRole.Main, DateTime.Today.AddYears(-1), driver, team);

            team.Contracts = new List<Contract> { contract };

            Assert.That(team.Contracts, Has.Count.EqualTo(1), "Contracts collection should contain exactly the contract that was assigned to it.");
            Assert.That(team.Contracts.First(), Is.SameAs(contract), "Contracts collection does not contain the same contract instance that was assigned to it.");
        }
    }
}
