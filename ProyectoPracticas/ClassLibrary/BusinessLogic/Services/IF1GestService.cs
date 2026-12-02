using F1Gest.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace F1Gest.Services
{
    public interface IF1GestService
    {
        // Borrar todos los datos de la BD
        void RemoveAllData();

        // Salvar todos los cambios que haya habido en el contexto de la aplicación desde la última vez que se hizo Commit
        void Commit();

        // Necesario para la inicialización de la BD
        void DBInitialization();

        //
        // CU 1 y CU 2: Pilotos y contratos
        //
        void AddDriver(Driver driver);
        IEnumerable<Team> GetTeams();
        IEnumerable<Driver> GetDriversDisp();
        void AddContract(Contract contract);

        //
        // CU 3: Participaciones en carrera
        //
        IEnumerable<Race> GetPendingRace();
        IEnumerable<Participation> GetParticipations(Race race);
        bool ContractOnDateFor(Contract contract, Race race);
        IEnumerable<Participation> GetPossibleParticipations(Race race);
        void AddParticipation(Participation participation);
        void RemoveParticipation(Participation participation);

        //
        // CU 4: Eventos / incidentes en carrera
        //
        IEnumerable<Race> GetAllRaces();
        void AddEvent(string description, int lap, DateTime timeStamp, Race race, IncidentType incidentType, IEnumerable<Participation> participantsList);

        //
        // CU 5: Poner evento bajo investigación
        //
        IEnumerable<Noted> getNotedFromRace(Race race);
        void setUnderInvestigation(Noted notedEvent, UnderInvestigation state);

        //
        // CU 6: Investigar un evento
        //
        IEnumerable<Noted> getNotedEventNotPunishedFromRace(Race race);
        void setNotFurtherAction(Noted noted);

        //
        // CU 7: Castigar un evento
        //
        void setPenalty(Noted noted, PenaltyApplication apply, PenaltyType type, Participation participation);
        IEnumerable<Participation> getInvolvedParticipationsInvestigated(Noted noted);

        //
        // CU 8: Listado de pilotos sancionados en una carrera
        //
        IEnumerable<Penalty> getPenaltiesFromRace(Race race);
    }
}