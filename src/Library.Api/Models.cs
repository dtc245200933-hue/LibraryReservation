// Cac bang trong database. Moi class tuong ung mot bang.
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
}

public class AppUser
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
}

public class Reservation
{
    public Guid Id { get; set; }
    public int BookId { get; set; }
    public string UserId { get; set; } = "";
    public string Status { get; set; } = "Pending";
    public DateTimeOffset CreatedAt { get; set; }
}