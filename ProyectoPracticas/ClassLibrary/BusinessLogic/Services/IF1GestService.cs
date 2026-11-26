using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using F1Gest.Entities;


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
        // A partir de aquí los necesarios para los CU solicitados
        //
        void AddDriver(Driver driver);

        IEnumerable<Team> GetTeams();
        IEnumerable<Driver> GetDriversDisp();
        void AddContract(Contract contract);



    }
}
