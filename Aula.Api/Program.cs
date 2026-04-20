var builder = WebApplication.CreateBuilder(args);


builder.Logging.ClearProviders();
builder.Logging.AddConsole();
//builder.services.AddEndpointsApiExplorer();
//builder.services.AddSwaggerGen();

var app = builder.Build();

app.RotasMatematica();
app.RotasUsuario();

app.Run();

//dotnet add package Swashuckle.AspNetCore
//dotnet add package microsoft.AspNetCore.OpenApi