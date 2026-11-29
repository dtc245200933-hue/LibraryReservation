using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Khi API khoi dong: tao bang neu chua co va nap du lieu mau.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    db.Database.EnsureCreated();

    if (!db.Books.Any())
    {
        db.Books.AddRange(
            new Book { Title = "Lap trinh C#", Author = "Nguyen Van A", TotalCopies = 3, AvailableCopies = 3 },
            new Book { Title = "Co so du lieu", Author = "Tran Thi B", TotalCopies = 2, AvailableCopies = 2 },
            new Book { Title = "Mang may tinh", Author = "Le Van C", TotalCopies = 1, AvailableCopies = 1 });
        db.Users.AddRange(
            new AppUser { Id = "SV001", FullName = "Sinh vien 1" },
            new AppUser { Id = "SV002", FullName = "Sinh vien 2" },
            new AppUser { Id = "SV003", FullName = "Sinh vien 3" });
        db.SaveChanges();
    }
}

// Kiem tra API dang chay.
app.MapGet("/", () => Results.Ok(new { service = "Library.Api", status = "running" }));

// CHUC NANG 1a: danh sach sach.
app.MapGet("/books", async (LibraryDbContext db) =>
{
    var books = await db.Books
        .OrderBy(b => b.Id)
        .Select(b => new BookDto(b.Id, b.Title, b.Author, b.TotalCopies))
        .ToListAsync();
    return Results.Ok(books);
});

// CHUC NANG 1b: chi tiet mot cuon sach.
app.MapGet("/books/{id:int}", async (int id, LibraryDbContext db) =>
{
    var book = await db.Books.FindAsync(id);
    return book is null
        ? Results.NotFound(new ApiError("BOOK_NOT_FOUND", "Khong tim thay sach."))
        : Results.Ok(new BookDto(book.Id, book.Title, book.Author, book.TotalCopies));
});

app.Run();

// DTO: du lieu API tra ve cho may khach (khong lo ra moi cot cua bang).
record BookDto(int Id, string Title, string Author, int TotalCopies);

// DTO loi thong nhat, giong chuong 2.
record ApiError(string Code, string Message);