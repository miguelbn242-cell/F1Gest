using System;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Persistence;
using F1Gest.Services;

namespace F1GestGUI
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Sustituye "EntityFrameworkDAL" por el nombre exacto de vuestra clase que implementa IDAL
            IDAL dal = new EntityFrameworkDAL(new F1GestDbContext());
            IF1GestService service = new F1GestService(dal);

            // Si la base de datos es nueva o está vacía, se cargan los datos iniciales.
            // Si ya tiene datos, no se toca, para que se conserven al reiniciar.
            if (!dal.GetAll<F1Championship>().Any())
                service.DBInitialization();

            Application.Run(new Form1(service));
        }
    }
}
