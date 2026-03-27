using Microsoft.EntityFrameworkCore;
using MyWebStore.Models.Entities;

namespace MyWebStore.Data
{
    /// <summary>
    /// Provides initial seed data for the application.
    /// Populates the database with predefined rooms and equipment variants
    /// during model creation to ensure the system has usable default data.
    /// </summary>
    public static class SeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Raum>().HasData(
                new Raum {
                    Id = 1,
                    PersonenKapazitaet = 20,
                    Groesse = 40,
                    Standardbestuhlung = "Tischgruppe",
                    Standardausstattung = "Whiteboard, WLAN",
                    Halbtagpreis = 150
                },
                new Raum {
                    Id = 2,
                    PersonenKapazitaet = 30,
                    Groesse = 55,
                    Standardbestuhlung = "Blockbestuhlung",
                    Standardausstattung = "Beamer, Lautsprecher",
                    Halbtagpreis = 120
                },
                new Raum {
                    Id = 3,
                    PersonenKapazitaet = 15,
                    Groesse = 30,
                    Standardbestuhlung = "Seminarbestuhlung",
                    Standardausstattung = "Pinnwand",
                    Halbtagpreis = 100
                },
                new Raum {
                    Id = 4,
                    PersonenKapazitaet = 40,
                    Groesse = 70,
                    Standardbestuhlung = "Seminarbestuhlung",
                    Standardausstattung = "Klimaanlage, Verdunkelungsvorhänge",
                    Halbtagpreis = 150
                },
                new Raum {
                    Id = 5,
                    PersonenKapazitaet = 10,
                    Groesse = 20,
                    Standardbestuhlung = "Tischkreis",
                    Standardausstattung = "WLAN, Steckdosen an jedem Platz",
                    Halbtagpreis = 70
                }
            );

            modelBuilder.Entity<Ausstattungsvariante>().HasData(
                new Ausstattungsvariante { Id = 1, Name = "Beamer mit Leinwand", Preis = 50 },
                new Ausstattungsvariante { Id = 2, Name = "Flipchart", Preis = 20 },
                new Ausstattungsvariante { Id = 3, Name = "Samsung Flip 85\"", Preis = 80 },
                new Ausstattungsvariante { Id = 4, Name = "PC's an allen Teilnehmerplätzen", Preis = 150 },
                new Ausstattungsvariante { Id = 5, Name = "Reihenbestuhlung mit Tischen", Preis = 30 },
                new Ausstattungsvariante { Id = 6, Name = "Kinobestuhlung", Preis = 25 },
                new Ausstattungsvariante { Id = 7, Name = "U-Form Bestuhlung", Preis = 35 },
                new Ausstattungsvariante { Id = 8, Name = "Pausengetränke", Preis = 10 }
            );
        }
    }
}
