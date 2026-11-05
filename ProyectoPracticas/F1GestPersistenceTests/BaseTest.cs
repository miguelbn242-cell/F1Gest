using F1Gest.Persistence;
using NUnit.Framework;

namespace F1GestPersistenceTests
{
    // Clase base de la que heredan todas las pruebas de persistencia.
    // Se encarga de dejar la base de datos limpia antes y después de cada prueba.
    public abstract class BaseTest
    {
        protected IDAL dal;

        [SetUp]
        public void SetUpDatabase()
        {
            dal = new EntityFrameworkDAL(new F1GestDbContext());
            dal.RemoveAllData();
        }

        [TearDown]
        public void CleanUpDatabase()
        {
            dal.RemoveAllData();
        }

        // Un DbContext de EF mantiene en memoria (identity map) los objetos que ya ha insertado,
        // así que volver a preguntar con el mismo "dal" no demuestra que los datos se hayan
        // guardado realmente en la base de datos. Por eso las comprobaciones se hacen con un
        // IDAL respaldado por un DbContext nuevo, que obliga a leer de la base de datos.
        protected static IDAL NewDalForVerification()
        {
            return new EntityFrameworkDAL(new F1GestDbContext());
        }
    }
}
