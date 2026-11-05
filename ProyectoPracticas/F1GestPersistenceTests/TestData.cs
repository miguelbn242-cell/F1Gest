using System;
using F1Gest.Entities;

namespace F1GestPersistenceTests
{
    // Datos y factorías de ejemplo, basados en los que se usan en los proyectos
    // "3-DBTest" y "4-BusinessLogicTest", para no duplicar valores mágicos en cada prueba.
    //
    // Se usan métodos de factoría (en lugar de propiedades estáticas con instancias ya creadas)
    // porque cada prueba borra y vuelve a crear la base de datos: si se compartiera la misma
    // instancia entre pruebas, EF podría considerarla ya insertada y dar resultados inconsistentes.
    public static class TestData
    {
        public static int EXPECTED_EMPTY_LIST_COUNT = 0;

        // F1CHAMPIONSHIP
        // string aRegulation, int aYear
        public static string EXPECTED_CHAMPIONSHIP_REGULATION = "https://www.fia.com/regulation/category/110";
        public static int EXPECTED_CHAMPIONSHIP_YEAR = 2026;

        public static F1Championship CreateChampionship()
        {
            return new F1Championship(EXPECTED_CHAMPIONSHIP_REGULATION, EXPECTED_CHAMPIONSHIP_YEAR);
        }

        // CIRCUIT
        // string aCountry, double aKms, string aName
        public static string EXPECTED_CIRCUIT_COUNTRY = "Australia";
        public static double EXPECTED_CIRCUIT_KMS = 5.303;
        public static string EXPECTED_CIRCUIT_NAME = "Albert Park";

        public static Circuit CreateCircuit()
        {
            return new Circuit(EXPECTED_CIRCUIT_COUNTRY, EXPECTED_CIRCUIT_KMS, EXPECTED_CIRCUIT_NAME);
        }

        // RACE
        // DateTime aDate, int aLaps, F1Championship aChampionship, Circuit aCircuit
        public static DateTime EXPECTED_RACE_DATE = new DateTime(2026, 3, 8);
        public static int EXPECTED_RACE_LAPS = 58;

        public static Race CreateRace(F1Championship aChampionship, Circuit aCircuit)
        {
            return new Race(EXPECTED_RACE_DATE, EXPECTED_RACE_LAPS, aChampionship, aCircuit);
        }

        // TEAM
        // string aHeadquarter, string aName, string aTeamPrincipal
        public static string EXPECTED_TEAM_HEADQUARTER = "Austria";
        public static string EXPECTED_TEAM_NAME = "Red Bull Racing";
        public static string EXPECTED_TEAM_PRINCIPAL = "Laurent Mekies";

        public static Team CreateTeam()
        {
            return new Team(EXPECTED_TEAM_HEADQUARTER, EXPECTED_TEAM_NAME, EXPECTED_TEAM_PRINCIPAL);
        }

        // DRIVER
        // string aCode, string aName, string aNationality, int aNumber
        public static string EXPECTED_DRIVER_CODE = "VER";
        public static string EXPECTED_DRIVER_NAME = "Max Verstappen";
        public static string EXPECTED_DRIVER_NATIONALITY = "Holandés";
        public static int EXPECTED_DRIVER_NUMBER = 3;

        public static Driver CreateDriver()
        {
            return new Driver(EXPECTED_DRIVER_CODE, EXPECTED_DRIVER_NAME, EXPECTED_DRIVER_NATIONALITY, EXPECTED_DRIVER_NUMBER);
        }

        // CONTRACT
        // DateTime aEndContract, DriverRole aRole, DateTime aStart, Driver aDriver, Team aTeam
        // El constructor de Contract exige que la fecha actual esté entre Start y EndContract,
        // así que se usa un rango de fechas amplio para que las pruebas no dependan de cuándo se ejecuten.
        public static DateTime EXPECTED_CONTRACT_START = new DateTime(2020, 1, 1);
        public static DateTime EXPECTED_CONTRACT_END = new DateTime(2035, 12, 31);
        public static DriverRole EXPECTED_CONTRACT_ROLE = DriverRole.Main;

        public static Contract CreateContract(Driver aDriver, Team aTeam)
        {
            return new Contract(EXPECTED_CONTRACT_END, EXPECTED_CONTRACT_ROLE, EXPECTED_CONTRACT_START, aDriver, aTeam);
        }

        // PARTICIPATION
        // Contract aContract, Race aRace
        public static Participation CreateParticipation(Contract aContract, Race aRace)
        {
            return new Participation(aContract, aRace);
        }

        // EVENT
        // string aDescription, int aLap, DateTime aTimeStamp, Race aRace
        public static string EXPECTED_EVENT_DESCRIPTION = "Comienzo de la carrera";
        public static int EXPECTED_EVENT_LAP = 0;
        public static DateTime EXPECTED_EVENT_TIMESTAMP = new DateTime(2026, 3, 8, 15, 0, 0);

        public static Event CreateEvent(Race aRace)
        {
            return new Event(EXPECTED_EVENT_DESCRIPTION, EXPECTED_EVENT_LAP, EXPECTED_EVENT_TIMESTAMP, aRace);
        }

        // NOTED
        // string aDescription, int aLap, DateTime aTimeStamp, IncidentType aIncidentType, Race aRace
        public static string EXPECTED_NOTED_DESCRIPTION = "Salida de pista de Verstappen";
        public static int EXPECTED_NOTED_LAP = 12;
        public static DateTime EXPECTED_NOTED_TIMESTAMP = new DateTime(2026, 3, 8, 15, 20, 0);
        public static IncidentType EXPECTED_NOTED_INCIDENTTYPE = IncidentType.OffTrack;

        public static Noted CreateNoted(Race aRace)
        {
            return new Noted(EXPECTED_NOTED_DESCRIPTION, EXPECTED_NOTED_LAP, EXPECTED_NOTED_TIMESTAMP, EXPECTED_NOTED_INCIDENTTYPE, aRace);
        }

        // PENALTY
        // PenaltyApplication aApplication, PenaltyType aType, Noted aNotedEvent, Participation aParticipation
        public static PenaltyApplication EXPECTED_PENALTY_APPLICATION = PenaltyApplication.Driver;
        public static PenaltyType EXPECTED_PENALTY_TYPE = PenaltyType.FiveSeconds;

        public static Penalty CreatePenalty(Noted aNotedEvent, Participation aParticipation)
        {
            return new Penalty(EXPECTED_PENALTY_APPLICATION, EXPECTED_PENALTY_TYPE, aNotedEvent, aParticipation);
        }
    }
}
