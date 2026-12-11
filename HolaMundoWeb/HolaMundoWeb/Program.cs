using HolaMundoWeb;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Instanciamos el servicio que creamos en la otra clase
var greetingService = new GreetingService();

// Definimos la ruta raiz para que devuelva el HTML
app.MapGet("/", () => Results.Content(greetingService.GetHtml(), "text/html"));

app.Run();