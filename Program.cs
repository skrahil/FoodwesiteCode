var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

var rides = new List<Ride>
{
    new("Mumbai to Lonavala Sunrise Run", "Easy", "Sat 6 Dec", 130, "Expressway at dawn, chai at Khandala, back by noon."),
    new("Konkan Coast to Goa", "Moderate", "Fri 19 Dec", 590, "Three days of coastal highway, ferries and beach stops."),
    new("Pune to Mahabaleshwar Ghats", "Moderate", "Sun 4 Jan", 260, "Twisties through the Western Ghats and strawberry farms."),
    new("Manali to Leh Expedition", "Hard", "Jun 2027", 480, "Rohtang, Baralacha La and Khardung La over eight days."),
    new("Spiti Valley Circuit", "Hard", "Jul 2027", 750, "High passes, river crossings and the world's highest villages."),
    new("Karjat Night Ride", "Easy", "Sat 13 Dec", 80, "Short evening ride with a bonfire dinner."),
};

var bikes = new List<Bike>
{
    new("Royal Enfield Himalayan 450", 452, "Adventure", "Long-distance touring and rough roads."),
    new("KTM 390 Adventure", 373, "Adventure", "Light, quick and good off the tarmac."),
    new("Triumph Speed 400", 398, "Roadster", "Everyday city riding and weekend runs."),
    new("Royal Enfield Classic 350", 349, "Cruiser", "Relaxed highway cruising."),
};

app.MapGet("/api/rides", () => rides);
app.MapGet("/api/bikes", () => bikes);

app.MapPost("/api/join", (Member m, ILogger<Program> log) =>
{
    if (string.IsNullOrWhiteSpace(m.Name) || string.IsNullOrWhiteSpace(m.Email) || !m.Email.Contains('@'))
        return Results.BadRequest(new { message = "Enter your name and a valid email." });
    log.LogInformation("New rider: {Name}, {Email}, bike {Bike}", m.Name, m.Email, m.Bike);
    return Results.Ok(new { message = $"Welcome to the crew, {m.Name}. We'll email you the next ride details." });
});

app.Run();

record Ride(string Title, string Level, string Date, int Km, string Description);
record Bike(string Name, int Cc, string Type, string BestFor);
record Member(string Name, string Email, string Bike);
