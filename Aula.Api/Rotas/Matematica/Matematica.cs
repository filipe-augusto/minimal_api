
public static class Matematica
{

 public static void RotasMatematica(this WebApplication app)
    {        
app.MapGet("/multiplica/{n1}/{n2}",(ILogger<Program> logger,decimal n1, decimal n2) =>
{
    var resultado = n1* n2;
    logger.LogInformation($"valor : {resultado}");
    return resultado;
});

app.MapGet("/soma", (ILogger<Program> logger, decimal v1, decimal v2) =>
{
   logger.LogInformation("entrando na soma");
   var resultado =  v1 + v2;
   return resultado;
});

app.MapGet("/dividir", (ILogger<Program> logger, decimal v1, decimal v2) =>
{
var resultado = v1 / v2;
    logger.LogInformation($"valor da divisão: {resultado}");
    return resultado;
});



    }   
}