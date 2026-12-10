using Microsoft.EntityFrameworkCore;
using Rechnungsarchiv.Api.Models;

namespace Rechnungsarchiv.Api.Data;

// Der DbContext ist die Verbindung zur Datenbank.
// Jede DbSet-Eigenschaft steht fuer eine Tabelle.
// Java-Gegenstueck: EntityManager bzw. die Repositories in Spring Data JPA.
public class ArchivDbContext(DbContextOptions<ArchivDbContext> options) : DbContext(options)
{
    public DbSet<Kunde> Kunden => Set<Kunde>();
    public DbSet<Rechnung> Rechnungen => Set<Rechnung>();

    // Hier wird festgelegt, wie die Klassen in Tabellen uebersetzt werden.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kunde>(kunde =>
        {
            kunde.Property(k => k.Name).HasMaxLength(100);   // NVARCHAR(100)
            kunde.Property(k => k.Stadt).HasMaxLength(100);
        });

        modelBuilder.Entity<Rechnung>(rechnung =>
        {
            rechnung.Property(r => r.Nummer).HasMaxLength(30);
            rechnung.HasIndex(r => r.Nummer).IsUnique();       // keine Rechnungsnummer doppelt
            rechnung.Property(r => r.Betrag).HasPrecision(10, 2); // DECIMAL(10,2)

            // 1:n-Beziehung: ein Kunde hat viele Rechnungen
            rechnung.HasOne(r => r.Kunde)
                    .WithMany(k => k.Rechnungen)
                    .HasForeignKey(r => r.KundeId)
                    .OnDelete(DeleteBehavior.Restrict);         // Kunde mit Rechnungen darf nicht geloescht werden
        });
    }
}
