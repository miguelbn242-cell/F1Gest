using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using F1Gest.Entities;
using F1Gest.Persistence;


namespace F1Gest.Services
{
    public class F1GestService: IF1GestService
    {
        private readonly IDAL dal;

        public F1GestService(IDAL dal)
        {
            this.dal = dal;
        }

        /// <summary>
        /// Borra todos los datos de la BD
        /// </summary>
        public void RemoveAllData()
        {
            dal.RemoveAllData();
        }

        /// <summary>
        /// Salva todos los cambios que haya habido en el contexto de la aplicación desde la última vez que se hizo Commit
        /// </summary>
        public void Commit()
        {
            dal.Commit();
        }

        /// <summary>
        /// Inicializa los datos para que haya ciertos datos para poder usarlos luego
        /// </summary>
        public void DBInitialization()
        {
            RemoveAllData();

            // Dar de alta ciertos datos relevantes para el sistema

            F1Championship f12026 = new F1Championship("https://www.fia.com/regulation/category/110", 2026);
            SaveF1Championship(f12026);

            Circuit cAlbert = new Circuit("Australia", 5.303, "Albert Park");
            SaveCircuit(cAlbert);
            Circuit cShanghai = new Circuit("China", 5.451, "Shanghai");
            SaveCircuit(cShanghai);
            Circuit cCatalunya = new Circuit("España", 4.627, "Catalunya");
            SaveCircuit(cCatalunya);
            Circuit cLasVegas = new Circuit("EE.UU.", 3.650, "Las Vegas");
            SaveCircuit(cLasVegas);
            Circuit cLosail = new Circuit("Catar", 5.380, "Losail");
            SaveCircuit(cLosail);
            Circuit cYas = new Circuit("Abu Dabi", 5.554, "Yas Marina");
            SaveCircuit(cYas);

            Race rAlbert = new Race(new DateTime(2026, 3, 8), 58, f12026, cAlbert); //2601
            SaveRace(rAlbert);
            Race rShanghai = new Race(new DateTime(2026, 3, 15), 56, f12026, cShanghai); //2602
            SaveRace(rShanghai);
			//
			// PARA LAS PRUEBAS CON LOS ALUMNOS HABRÁ QUE DEFINIR UNA CARRERA POSTERIOR A LA FECHA DE ENTREGA
			// SI QUIERO QUE SEA ESTA TOCARÁ PONER LA FECHA DE 23/12/26 PAR ALA ENTREGA FINAL
			// Y 31/01/27 PERO HABRÁ QUE PROBAR LOS CONTRATOS DE LOS PILOTOS
			//
            Race rLasVegas = new Race(new DateTime(2026, 11, 22), 50, f12026, cLasVegas); // 2622, 
            SaveRace(rLasVegas);
            Race rLosail = new Race(new DateTime(2026, 11, 29), 57, f12026, cLosail); // 2623, 
            SaveRace(rLosail);
            Race rYas = new Race(new DateTime(2026, 12, 6), 58, f12026, cYas); // 2624, 
            SaveRace(rYas);
            // Dos carrera posteriores para las pruebas tanto en la entrega final como en la recuperación
            Race rTest1 = new Race(new DateTime(2027, 2, 21), 66, f12026, cCatalunya); // 2629, 
            SaveRace(rTest1);
            Race rTest2 = new Race(new DateTime(2027, 2, 28), 66, f12026, cCatalunya); // 2630, 
            SaveRace(rTest2);

            Team redBull = new Team("Milton Key, Reino Unido", "Oracle Red Bull Racing", "Laurent Mekies");
            SaveTeam(redBull);
            Team aston = new Team("Silverstone, Reino Unido", "Aston Martin Aramco Formula One", "Adrian Newey");
            SaveTeam(aston);
            Team ferrari = new Team("Maranello, Italia", "Scuderia Ferrari HP", "Fred Vasseur");
            SaveTeam(ferrari);
            Team mercedes = new Team("Brakley, Reino Unido", "Mercedes-AMG Petronas Formula One", "Toto Wolf");
            SaveTeam(mercedes);

        }

        private void SaveF1Championship(F1Championship championship)
        {
            // Restricción: No pueden haber dos campeonatos en el mismo año
            if (dal.GetById<F1Championship>(championship.Year) == null)
            {
                dal.Insert<F1Championship>(championship);
                dal.Commit();
            }
            else throw new ServiceException("F1Championship already exists");
        }

        private void SaveCircuit(Circuit circuit)
        {
            // Restricción: No puede haber dos circuitos con el mismo nombre
            //if (!dal.GetWhere<Circuit>(x => x.Name == circuit.Name).Any())
            if (dal.GetById<Circuit>(circuit.Name) == null)
            {
                dal.Insert<Circuit>(circuit);
                dal.Commit();
            }
            else throw new ServiceException("Circuit with Name " + circuit.Name + " already exists");
        }

        private void SaveRace(Race race)
        {
            // Restricción: No puede haber dos carrera en la misma fecha
            if (!dal.GetWhere<Race>(x => x.Date == race.Date).Any())
            {
                dal.Insert<Race>(race);
                dal.Commit();
            }
            else throw new ServiceException("There is already a race on date " + race.Date);
        }

        private void SaveTeam(Team team)
        {
            // Restricción: No puede haber dos equipos con el mismo nombre
            if (dal.GetById<Team>(team.Name) == null)
            {
                dal.Insert<Team>(team);
                dal.Commit();
            }
            else throw new ServiceException("Team with Name " + team.Name + " already exists");
        }

        //
        // Resto de métodos necesarios para el servicio
        //

        public void AddDriver(Driver driver)
        {
            if (driver == null)
                throw new ServiceException("El piloto no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(driver.Code))
                throw new ServiceException("Introduce el código del piloto.");

            if (string.IsNullOrWhiteSpace(driver.Name))
                throw new ServiceException("Introduce el nombre del piloto.");

            if (string.IsNullOrWhiteSpace(driver.Nationality))
                throw new ServiceException("Introduce la nacionalidad del piloto.");

            // Mismo intervalo que ya permite vuestro formulario.
            if (driver.Number < 1 || driver.Number > 99)
                throw new ServiceException(
                    "El número del piloto debe estar entre 1 y 99.");

            driver.Code = driver.Code.Trim();
            driver.Name = driver.Name.Trim();
            driver.Nationality = driver.Nationality.Trim();

            if (dal.GetById<Driver>(driver.Code) != null)
                throw new ServiceException(
                    "Ya existe un piloto con el código " + driver.Code + ".");

            dal.Insert(driver);
            dal.Commit();
        }

        public IEnumerable<Team> GetTeams()
        {
            return dal.GetAll<Team>();
        }

        public IEnumerable<Driver> GetDriversDisp()
        {
            DateTime today = DateTime.Today;
            var busyDriverCodes = dal.GetAll<Contract>()
                .Where(c => c != null &&
                            c.Driver != null &&
                            c.Start.Date <= today &&
                            c.EndContract.Date >= today)
                .Select(c => c.Driver.Code)
                .ToHashSet();

            return dal.GetAll<Driver>()
                .Where(d => d != null && !busyDriverCodes.Contains(d.Code));
        }

        public void AddContract(Contract contract)
        {
            //excepciones posibles: piloto NO disponible (o no existenete)
            //                      equipo no existente
            //                      contrato no incluye fecha de hoy

            DateTime today = DateTime.Today;


            if (contract == null)
                throw new ServiceException("Contract can't be null.");

            if (contract.Driver ==   null || dal.GetById<Driver>(contract.Driver.Code) == null)
                throw new ServiceException("The driver doesn't exist.");

            if (contract.Team == null || dal.GetById<Team>(contract.Team.Name) == null)
                throw new ServiceException("This team doesn't exist.");

            bool isAvailable = GetDriversDisp().Any(d => d.Code == contract.Driver.Code);

            if (!isAvailable)
                throw new ServiceException("The driver is not available.");

            if (contract.EndContract.Date < contract.Start.Date)
                throw new ServiceException("Contract end date cannot be earlier than start date.");

            if (contract.Start.Date > today || contract.EndContract.Date < today)
                throw new ServiceException("Contract date must include today");


            if (!Enum.IsDefined(typeof(DriverRole), contract.Role))
                throw new ServiceException("Selecciona un rol válido.");
            dal.Insert<Contract>(contract);
            dal.Commit();
        }

        public IEnumerable<Race> GetPendingRace()
        {

            DateTime today = DateTime.Today;

            return dal.GetAll<Race>().Where(d => d.Date.Date>=today);
        }

        public IEnumerable<Participation> GetParticipations(Race race)
        {
            if (race == null)
                return Enumerable.Empty<Participation>();

            return dal.GetAll<Participation>().Where(d => d.Race != null && d.Race == race);
        }

        public Boolean ContractOnDateFor(Contract contract,Race race)
        {
            if(contract == null || race == null)
                return false;
            if (contract.EndContract.Date < race.Date.Date || contract.Start.Date > race.Date.Date)
                return false;
            return true;    
        }

        public IEnumerable<Participation> GetPossibleParticipations(Race race)
        {
            if (race == null)
                return Enumerable.Empty<Participation>();

            List<Participation> currentParticipations = GetParticipations(race).ToList();

            return dal.GetAll<Contract>()
                .Where(c =>
                    c != null &&
                    c.Driver != null &&
                    c.Team != null &&
                    ContractOnDateFor(c, race) &&
                    !currentParticipations.Any(p =>
                        p.Contract != null &&
                        p.Contract.Driver != null &&
                        p.Contract.Driver.Code == c.Driver.Code) &&
                    currentParticipations.Count(p =>
                        p.Contract != null &&
                        p.Contract.Team != null &&
                        p.Contract.Team.Name == c.Team.Name) < 2)
                .Select(c => new Participation(c,race));
        }
        public void AddParticipation(Participation participation)
        {
            if (participation == null)
                throw new ServiceException("Participation Doesn`t exist");
            if (participation.Race == null)
                throw new ServiceException("Race Doesn`t exist");
            if (participation.Contract == null)
                throw new ServiceException("contract Doesn`t exist");
            if (participation.Race.Date.Date < DateTime.Today)
                throw new ServiceException("Cannot add a participation to a past race.");
            

            List<Participation> possibleParticipations = GetPossibleParticipations(participation.Race).ToList();



            bool isPossible = possibleParticipations.Any(p =>
                                                         p.Contract != null &&
                                                         p.Contract.Id == participation.Contract.Id &&
                                                         ContractOnDateFor(participation.Contract, participation.Race));


            if (isPossible)
            {
                dal.Insert<Participation>(participation);
                dal.Commit();
            }
            else
                throw new ServiceException("this participation is invalid for this race");

        }

        public void RemoveParticipation(Participation participation)
        {
            if (participation == null)
                throw new ServiceException("Participation doesn't exist.");
            if (participation.Race == null)
                throw new ServiceException("Race doesn't exist.");
            if (participation.Contract == null)
                throw new ServiceException("Contract doesn't exist.");
            if (participation.Contract.Driver == null)
                throw new ServiceException("Driver doesn't exist.");
            if (participation.Race.Date.Date < DateTime.Today)
                throw new ServiceException("Cannot eliminate a participation to a past race.");

            List<Participation> currentParticipations = GetParticipations(participation.Race).ToList();
                
            Participation existing = currentParticipations.FirstOrDefault(d =>
                d.Contract != null &&
                d.Race != null &&
                d.Contract.Driver != null &&
                d.Contract.Driver.Code == participation.Contract.Driver.Code);

            if (existing != null)
            {
                dal.Delete<Participation>(existing);
                dal.Commit();
            }
            else
                throw new ServiceException("Participation couldn't be erased.");
        }


        public IEnumerable<Race> GetAllRaces()
        {
            return dal.GetAll<Race>();
        }

        public void AddEvent(string description, int lap, DateTime timeStamp, Race race, IncidentType incidentType, IEnumerable<Participation> participantsList)
        {

            if (race == null) 
                throw new ServiceException("Race doesn´t exists.");
            if (string.IsNullOrEmpty(description))
                throw new ServiceException("Description needed");
            if (lap <= 0)
                throw new ServiceException("Lap can not be negative or zero");

            if (participantsList == null || !participantsList.Any(p => p != null))
                throw new ServiceException("At least one participant must be involved.");

            List < Participation > validParticipants = participantsList
             .Where(p => p != null)
             .GroupBy(p => p.Contract?.Driver?.Code)
             .Select(g => g.First())    
             .ToList();

            List<Participation> raceParticipants = GetParticipations(race).ToList();

            bool allInRace = validParticipants.All(d =>
            d.Contract != null &&
            d.Contract.Driver != null &&
            d.Contract.Team != null &&
            raceParticipants.Any(c =>
            c.Contract != null &&
            c.Contract.Driver != null &&
            c.Contract.Team != null &&
            c.Contract.Driver.Code == d.Contract.Driver.Code));

            if (!allInRace)
                throw new ServiceException("Every event participant must be a race participant");

            Event newEvent;

            if(incidentType == IncidentType.None)
            {
                 newEvent = new Event(description, lap, timeStamp, race);
            }
            else 
            {
                 newEvent  = new Noted(description, lap, timeStamp,incidentType, race);
            }


            foreach (Participation p in validParticipants)
            {
                newEvent.AddParticipant(p);
            }

            dal.Insert<Event>(newEvent);
            dal.Commit();
        }

        public IEnumerable<Noted> getNotedFromRace(Race race)
        {
            if (race == null)
                throw new ServiceException("race can not be null");

            return dal.GetAll<Noted>().Where(n => n != null &&
                                             n.Race != null &&
                                             n.Investigated == UnderInvestigation.None &&
                                             n.Race == race).OrderBy(n=> n.TimeStamp);
        }


        public void setUnderInvestigation(
        Noted notedEvent, UnderInvestigation state)
        {
            if (notedEvent == null)
                throw new ServiceException("Selecciona un evento.");

            if (notedEvent.Investigated != UnderInvestigation.None)
                throw new ServiceException("Este evento ya ha sido revisado.");

            if (state != UnderInvestigation.Yes &&
                state != UnderInvestigation.NotNecessary)
                throw new ServiceException("Selecciona una decisión válida.");

            notedEvent.Investigated = state;
            dal.Commit();
        }

        // CU6
        public IEnumerable<Noted> getNotedEventNotPunishedFromRace(Race race)
        {
            if(race == null) 
                throw new ServiceException("race can not be null");


            List<Penalty> penalties =dal.GetAll<Penalty>().Where(p=> p != null &&
                                                     p.NotedEvent != null).ToList();

            return dal.GetAll<Noted>().Where(n => n != null &&
                                             n.Race != null &&
                                             n.Race == race &&
                                             n.Investigated == UnderInvestigation.Yes &&
                                             !penalties.Any(p => p.NotedEvent == n))
                                             .OrderBy(n=> n.TimeStamp);
                    
        }

        public void setNotFurtherAction (Noted noted)
        {
            if (noted == null) throw new ServiceException("Noted can not be null");

            if (noted.Investigated != UnderInvestigation.Yes)
                throw new ServiceException("Noted event must be under investigation.");

            
            List<Penalty> penalties = dal.GetAll<Penalty>().Where(p => p != null &&
                                                     p.NotedEvent != null).ToList();


            bool alreayPunished = penalties.Any(p => p != null &&
                                                p.NotedEvent != null &&
                                                p.NotedEvent == noted);
            if (alreayPunished)
            {
                throw new ServiceException("Noted event has been already punished");
            }

            Participation participant = noted.InvolvedParticipants
         .OrderBy(p => p.Id)
         .FirstOrDefault();

            if (participant == null)
                throw new ServiceException(
                    "El evento no tiene participantes involucrados.");

            Penalty penalty = new Penalty(
                PenaltyApplication.None,
                PenaltyType.NoFurtherAction,
                noted,
                participant);
            dal.Insert(penalty);
            dal.Commit();
        }

        public void setPenalty(Noted noted, PenaltyApplication apply, PenaltyType type, Participation participation)
        {
            if (noted == null)
                throw new ServiceException("Noted can not be null.");

            if (participation == null)
                throw new ServiceException("Participation can not be null.");

            if (noted.Investigated != UnderInvestigation.Yes)
                throw new ServiceException("Noted event must be under investigation.");

            if (apply == PenaltyApplication.None || type == PenaltyType.NoFurtherAction)
                throw new ServiceException("A valid penalty application and type must be provided.");

            if (!getInvolvedParticipationsInvestigated(noted).Contains(participation))
                throw new ServiceException("Participation is not involved in the investigated event.");

            bool alreadyPunished = dal.GetAll<Penalty>()
                .Any(p => p != null && p.NotedEvent == noted);

            if (alreadyPunished)
                throw new ServiceException("Noted event has been already punished.");

            Penalty penalty = new Penalty(apply, type, noted, participation);
            dal.Insert(penalty);
            dal.Commit();
        }

        public IEnumerable<Participation> getInvolvedParticipationsInvestigated(Noted noted)
        {
            if (noted == null)
                throw new ServiceException("Noted can not be null.");

            if (noted.Investigated != UnderInvestigation.Yes)
                throw new ServiceException("Noted event must be under investigation.");

            if (noted.InvolvedParticipants == null)
                return Enumerable.Empty<Participation>();

            return noted.InvolvedParticipants
                .Where(p => p != null)
                .ToList();
        }


        public IEnumerable<Penalty> getPenaltiesFromRace(Race race)
        {
            if (race == null)
                throw new ServiceException("Race can not be null.");

            return dal.GetAll<Penalty>()
                .Where(p => p != null &&
                            p.NotedEvent != null &&
                            p.NotedEvent.Race != null &&
                            p.NotedEvent.Race == race &&
                            p.Participation != null &&
                            p.Type != PenaltyType.NoFurtherAction &&
                            p.Application != PenaltyApplication.None)
                .OrderBy(p => p.NotedEvent.TimeStamp)
                .ToList();
        }


    }   
}
