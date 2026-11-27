var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();   // serves wwwroot/index.html at "/"
app.UseStaticFiles();

var menu = new List<Dish>
{
    new("Butter Chicken", "North Indian", "Tandoor-roasted chicken in a silky tomato, butter and fenugreek gravy.", 420, false),
    new("Paneer Tikka Masala", "North Indian", "Charred cottage cheese in a smoky onion-tomato masala.", 380, true),
    new("Dal Makhani", "North Indian", "Black lentils simmered overnight with cream and butter.", 320, true),
    new("Hyderabadi Dum Biryani", "Rice", "Basmati and spiced mutton sealed in a pot and cooked on dum.", 480, false),
    new("Vegetable Biryani", "Rice", "Saffron basmati layered with seasonal vegetables and mint.", 340, true),
    new("Masala Dosa", "South Indian", "Crisp fermented crepe filled with spiced potato, with sambar and chutneys.", 220, true),
    new("Chettinad Chicken", "South Indian", "Pepper-heavy chicken curry with freshly roasted spices.", 400, false),
    new("Pav Bhaji", "Street Food", "Mumbai-style mashed vegetable curry with buttered pav.", 200, true),
    new("Vada Pav", "Street Food", "Spiced potato fritter in a soft bun with garlic chutney.", 90, true),
    new("Rogan Josh", "North Indian", "Kashmiri lamb curry coloured with chillies and finished with fennel.", 460, false),
    new("Gulab Jamun", "Dessert", "Milk-solid dumplings in rose and cardamom syrup.", 150, true),
    new("Masala Chai", "Drinks", "Assam tea simmered with ginger, cardamom and milk.", 70, true),
};

app.MapGet("/api/menu", () => menu);

app.MapPost("/api/reserve", (Reservation r, ILogger<Program> log) =>
{
    if (string.IsNullOrWhiteSpace(r.Name) || r.Guests < 1 || r.Guests > 20)
        return Results.BadRequest(new { message = "Enter your name and 1 to 20 guests." });
    log.LogInformation("Reservation: {Name}, {Guests} guests on {When}", r.Name, r.Guests, r.When);
    return Results.Ok(new { message = $"Thank you, {r.Name}. We'll hold a table for {r.Guests}." });
});

app.Run();

record Dish(string Name, string Category, string Description, int Price, bool Veg);
record Reservation(string Name, int Guests, string When);
