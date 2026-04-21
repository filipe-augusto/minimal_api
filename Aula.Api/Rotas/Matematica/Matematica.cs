
using System.Diagnostics;

public static class Matematica
{

 public static void RotasMatematica(this WebApplication app)
    {        
app.MapGet("/multiplica/{n1}/{n2}",(ILogger<Program> logger,decimal n1, decimal n2) =>
{
    var resultado = n1* n2;
    logger.LogInformation($"valor : {resultado}");
    return resultado;
}).WithTags("Matematica")
.WithOpenApi(op =>
{
    op.Summary = "Multiplica dois números";
    op.Description = "Essa rota recebe dois números e retorna o resultado da multiplicação";
    return op;
});

app.MapGet("/soma", (ILogger<Program> logger, decimal v1, decimal v2) =>
{
   logger.LogInformation("entrando na soma");
   var resultado =  v1 + v2;
   return resultado;
}).WithTags("Matematica").WithOpenApi(op =>
{
    op.Summary = "Soma dois números";
    op.Description = "Essa rota recebe dois números e retorna o resultado da soma";
    return op;
});

app.MapGet("/dividir", (ILogger<Program> logger, decimal v1, decimal v2) =>
{
var resultado = v1 / v2;
    logger.LogInformation($"valor da divisão: {resultado}");
    return resultado;
}).WithTags("Matematica").WithOpenApi(op =>
{
    op.Summary = "Divide dois números";
    op.Description = "Essa rota recebe dois números e retorna o resultado da divisão";
    return op;
});

app.MapGet("/raizQuadrada", (ILogger<Program> logger, double v1) =>
{
    var resultado = Math.Sqrt(v1);
    logger.LogInformation($"valor da raiz quadrada: {resultado}");
    return resultado;
})
.WithTags("Matematica")
.AddEndpointFilter<MeuFiltro001>();


//MIDDLEWARE - INTERCEPTADOR DE REQUISIÇÕES
app.Use(async (context, next) =>
{
System.Console.WriteLine("MIDDLEWARE 1 - ANTES");
await next();
System.Console.WriteLine("MIDDLEWARE 1 - DEPOIS");
});
//MIDDLEWARE - INTERCEPTADOR DE REQUISIÇÕES
app.Use(async (context, next) =>
{
   var relogio = new System.Diagnostics.Stopwatch();
   relogio.Start();
    await next();
    relogio.Stop();
    System.Console.WriteLine($"ROTA {context.Request.Path} // tempo de reposta: {relogio.ElapsedMilliseconds}ms ");


});


    }   
}