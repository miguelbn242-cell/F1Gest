using System;
using System.Linq;
using System.Data.Entity.Validation;
using F1Gest.Entities;
using F1Gest.Persistence;
namespace DBTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            new Program();
        }
        Program()
        {
            try
            {
                IDAL dal = new EntityFrameworkDAL(new F1GestDbContext());
                CreateSampleDB(dal);
                PrintSampleDB(dal);
            }
            catch (Exception e)
            {
                PrintError(e);
            }
            Console.WriteLine("\nPulse una tecla para salir...");
            Console.ReadKey();
        }
        private void CreateSampleDB(IDAL dal)
        {
            dal.RemoveAllData();
            Console.WriteLine("CREANDO LOS DATOS Y ALMACENANDOLOS EN LA BD");
            Console.WriteLine("===========================================");
            Console.WriteLine("\n// CREACIÓN DE UN CAMPEONATO");
            F1Championship f12026 = new F1Championship("https://www.fia.com/regulation/category/110",
2026);
            dal.Insert<F1Championship>(f12026);
            dal.Commit();
            Console.WriteLine("\n// CREACIÓN DE CIRCUITO");
            Circuit cAlbert = new Circuit("Australia", 5.303, "Albert Park");
            dal.Insert<Circuit>(cAlbert);
            dal.Commit();
            Console.WriteLine("\n// CREACIÓN DE CARRERA");
            Race rAlbert = new Race(new DateTime(2026, 3, 8), 58, f12026, cAlbert);
            dal.Insert<Race>(rAlbert);
            dal.Commit();
            //
            // Populate here the rest of the database
            //
            Console.WriteLine("\n// CREACIÓN DEL SEGUNDO CIRCUITO Y SU CARRERA");
            Circuit cShangai = new Circuit("China", 5.451, "Shangai");
            dal.Insert<Circuit>(cShangai);
            dal.Commit();
            Race rShangai = new Race(new DateTime(2026, 3, 15), 56, f12026, cShangai);
            dal.Insert<Race>(rShangai);
            dal.Commit();
            Console.WriteLine("\n// CREACIÓN DE EQUIPO Y PILOTO");
            Team redBull = new Team("Austria", "Red Bull Racing", "Laurent Mekies");
            dal.Insert<Team>(redBull);
            Driver verstappen = new Driver("VER", "Max Verstappen", "Holandés", 3);
            dal.Insert<Driver>(verstappen);
            dal.Commit();
            Console.WriteLine("\n// CREACIÓN DEL CONTRATO (PILOTO PRINCIPAL)");
            Contract contract = new Contract(new DateTime(2027, 12, 31), DriverRole.Main, new
DateTime(2025, 1, 1), verstappen, redBull);
            dal.Insert<Contract>(contract);
            dal.Commit();
            Console.WriteLine("\n// CREACIÓN DE LA PARTICIPACIÓN EN ALBERT PARK");
            Participation pVerstappen = new Participation(contract, rAlbert);
            dal.Insert<Participation>(pVerstappen);
            dal.Commit();
            Console.WriteLine("\n// CREACIÓN DE EVENTOS (VUELTA 0 Y VUELTA 1)");
            Event eStart = new Event("Comienzo de la carrera", 0, new DateTime(2026, 3, 8, 15, 0, 0),
rAlbert);
            eStart.AddParticipant(pVerstappen);
            dal.Insert<Event>(eStart);
            Event eFinishLine = new Event("Paso por línea de meta", 1, new DateTime(2026, 3, 8, 15, 1, 40),
rAlbert);
            eFinishLine.AddParticipant(pVerstappen);
            dal.Insert<Event>(eFinishLine);
            dal.Commit();
            Console.WriteLine("\n// CREACIÓN DEL EVENTO ANOTADO (SALIDA DE PISTA, VUELTA 12)");
            Noted nOffTrack = new Noted("Salida de pista de Verstappen", 12, new DateTime(2026, 3, 8, 15,
20, 0), IncidentType.OffTrack, rAlbert);
            nOffTrack.AddParticipant(pVerstappen);
            dal.Insert<Noted>(nOffTrack);
            dal.Commit();
            Console.WriteLine("\n// EL EVENTO ANOTADO PASA A ESTAR INVESTIGADO");
            nOffTrack.Investigated = UnderInvestigation.Yes;
            dal.Commit();
            Console.WriteLine("\n// PENALIZACIÓN DE 5 SEGUNDOS A VERSTAPPEN");
            Penalty penalty = new Penalty(PenaltyApplication.Driver, PenaltyType.FiveSeconds, nOffTrack,
pVerstappen);
            dal.Insert<Penalty>(penalty);
            dal.Commit();
            Console.WriteLine("\n// LA PENALIZACIÓN SE CUMPLE DURANTE LA CARRERA");
            penalty.ServedDuringRace = true;
            dal.Commit();
        }
        private void PrintSampleDB(IDAL dal)
        {
            Console.WriteLine("\nCONTENIDO DE LA BD");
            Console.WriteLine("==================");
            Console.WriteLine("Campeonatos: " + dal.GetAll<F1Championship>().Count()
                + "   Circuitos: " + dal.GetAll<Circuit>().Count()
                + "   Carreras: " + dal.GetAll<Race>().Count());
            Console.WriteLine("Equipos: " + dal.GetAll<Team>().Count()
                + "   Pilotos: " + dal.GetAll<Driver>().Count()
                + "   Contratos: " + dal.GetAll<Contract>().Count()
                + "   Participaciones: " + dal.GetAll<Participation>().Count());
            Console.WriteLine("Eventos (incluye anotados): " + dal.GetAll<Event>().Count()
                + "   Eventos anotados: " + dal.GetAll<Noted>().Count()
                + "   Penalizaciones: " + dal.GetAll<Penalty>().Count());
            foreach (Penalty p in dal.GetAll<Penalty>())
                Console.WriteLine("Penalización " + p.Type + " a " + p.Participation.Contract.Driver.Name
                    + " por '" + p.NotedEvent.Description + "' - cumplida en carrera: " + p.ServedDuringRace);
        }
        private static void PrintError(Exception e)
        {
            Console.WriteLine("\n*** SE HA PRODUCIDO UN ERROR ***");
            while (e != null)
            {
                Console.WriteLine("ERROR: " + e.Message);
                if (e is DbEntityValidationException dbEx)
                {
                    foreach (var entity in dbEx.EntityValidationErrors)
                        foreach (var error in entity.ValidationErrors)
                            Console.WriteLine("   - " + entity.Entry.Entity.GetType().Name + "." +
error.PropertyName + ": " + error.ErrorMessage);
                }
                e = e.InnerException;
            }
        }
    }
}