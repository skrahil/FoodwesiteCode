var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

var rides = new List<Ride>
{
    new("Mumbai to Lonavala Sunrise Run", "Easy", "Sat 6 Dec", 130, "Expressway at dawn, chai at Khandala, back by noon.", "Rahil"),
    new("Konkan Coast to Goa", "Moderate", "Fri 19 Dec", 590, "Three days of coastal highway, ferries and beach stops.", "Rahil"),
    new("Pune to Mahabaleshwar Ghats", "Moderate", "Sun 4 Jan", 260, "Twisties through the Western Ghats and strawberry farms.", "Rahil"),
    new("Manali to Leh Expedition", "Hard", "Jun 2027", 480, "Rohtang, Baralacha La and Khardung La over eight days.", "Rahil"),
    new("Spiti Valley Circuit", "Hard", "Jul 2027", 750, "High passes, river crossings and the world's highest villages.", "Rahil"),
    new("Karjat Night Ride", "Easy", "Sat 13 Dec", 80, "Short evening ride with a bonfire dinner.", "Rahil"),
};

// Style picks the illustration. To use a real photo, put it in wwwroot/images and set Photo, e.g. "/images/himalayan.jpg"
var bikes = new List<Bike>
{
    new("KTM 350 EXC-F", 350, "Off-road", "offroad", "Trails, enduro and anywhere with no tarmac.", "/bike1.jpeg"),
    new("Royal Enfield Himalayan 450", 452, "Adventure", "adv", "Long-distance touring and rough roads.", "/bike2.jpg"),
    new("Triumph Bonneville Bobber", 1200, "Bobber", "bobber", "Low, wide and loud weekend cruising.", "/bobber.WEBP"),
    new("Yamaha XSR155", 155, "Neo-retro", "xsr", "Retro looks with sharp city manners.", "/yamahaxsr.jpeg"),
    new("Royal Enfield Continental GT 650", 648, "Cafe racer", "cafe", "Twisty roads and short fast runs.", "/th.WEBP"),
    new("Royal Enfield Meteor 350", 349, "Cruiser", "cruiser", "Relaxed highway miles.", "/metior.WEBP"),
};

app.MapGet("/api/rides", () => rides);
app.MapGet("/api/bikes", () => bikes);

app.MapPost("/api/join", (Member m, ILogger<Program> log) =>
{
    if (string.IsNullOrWhiteSpace(m.Name) || string.IsNullOrWhiteSpace(m.Email) || !m.Email.Contains('@'))
        return Results.BadRequest(new { message = "Enter your name and a valid email." });
    log.LogInformation("New rider: {Name}, {Email}, bike {Bike}", m.Name, m.Email, m.Bike);
    return Results.Ok(new { message = $"Welcome to the crew, {m.Name}. Rahil will email you the next ride details." });
});

app.Run();

record Ride(string Title, string Level, string Date, int Km, string Description, string Captain);
record Bike(string Name, int Cc, string Type, string Style, string BestFor, string Photo);
record Member(string Name, string Email, string Bike);
