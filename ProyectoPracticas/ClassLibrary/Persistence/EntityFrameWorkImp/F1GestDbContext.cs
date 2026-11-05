using System;
using System.Data.Entity;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;
using F1Gest.Entities;

namespace F1Gest.Persistence
{
    public class F1GestDbContext : DbContextISW
    {
        // DbSets for persistent classes in your case study
        // To be DONE by the student: add DbSet properties for all persistent classes in your case study

        public DbSet<F1Championship> F1Championships { get; set; }
        public DbSet<Race> Races { get; set; }
        public DbSet<Circuit> Circuits { get; set; }
        public DbSet<Participation> Participations { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Noted> Noteds { get; set; }
        public DbSet<Penalty> Penaltys { get; set; }

        public F1GestDbContext() : base("Name=F1GestDbConnection") //this is the connection string name
        {
            /*
            See DbContext.Configuration documentation
            */
            Configuration.ProxyCreationEnabled = true;
            Configuration.LazyLoadingEnabled = true;
        }

        static F1GestDbContext()
        {
            Database.SetInitializer<F1GestDbContext>(new DropCreateDatabaseIfModelChanges<F1GestDbContext>());
        }

       

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Evitar paths de borrado en cascada múltiples en SQL Server.
            // Participation -> Race y Event -> Race son relaciones required; si ambas usan cascade delete,
            // SQL Server puede lanzar el error de "multiple cascade paths" al intentar eliminar una Race.
            // Deshabilitar el borrado en cascada en al menos una de las relaciones resuelve el problema.

            // Participation.Race (required) -> desactivar cascade delete
            modelBuilder.Entity<Participation>()
                .HasRequired(p => p.Race)
                .WithMany(r => r.Participations)
                .WillCascadeOnDelete(false);

            // Event.Race (required) -> desactivar cascade delete
            modelBuilder.Entity<Event>()
                .HasRequired(e => e.Race)
                .WithMany(r => r.Events)
                .WillCascadeOnDelete(false);

            // Configurar explícitamente la relación many-to-many entre Event y Participation
            // para que EF use la tabla ParticipationEvents y claves previsibles.
            modelBuilder.Entity<Event>()
                .HasMany(e => e.InvolvedParticipants)
                .WithMany(p => p.Events)
                .Map(m =>
                {
                    m.ToTable("ParticipationEvents");
                    m.MapLeftKey("Event_Id");
                    m.MapRightKey("Participation_Id");
                });

        }

        // Generic method to clear all the data (except some relations if needed)
         public override void RemoveAllData()
        {
            clearSomeRelationships();

            base.RemoveAllData(); 
        }

        // Sometimes it is needed to clear some relationships explicitly 
        private void clearSomeRelationships()
        {
//            SaveChanges();
        }

    }
}

