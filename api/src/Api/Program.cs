var app = WebApplication.CreateBuilder(args).Build();

var designs = new[]
{
    new Design(1, "Cherry Chrome", 799, 60, ["#B8145F", "#FF7AB8"]),
    new Design(2, "Lavender Aura", 999, 75, ["#6D3FD1", "#B9A1FF"]),
    new Design(3, "Midnight French", 699, 45, ["#24141F", "#F8EEF6"])
};

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/v1/designs", () => designs);

app.Run();

record Design(int Id, string Title, int Price, int Minutes, string[] Colors);
