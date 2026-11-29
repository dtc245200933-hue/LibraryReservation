using Microsoft.EntityFrameworkCore;

// DbContext la "cau noi" giua code C# va database.
public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
}