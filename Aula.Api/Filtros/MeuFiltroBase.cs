public class MeuFiltroBase : IEndpointFilter
{

protected readonly ILogger _logger;
private readonly string _nomeFiltro;

public MeuFiltroBase(ILoggerFactory loggerFactory)
{
    _logger = loggerFactory.CreateLogger<MeuFiltroBase>();
    _nomeFiltro = GetType().Name;
}

public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
{
    _logger.LogInformation($"FILTRO {_nomeFiltro} - ANTES");
    var resultado = next(context);
    _logger.LogInformation($"FILTRO {_nomeFiltro} - DEPOIS");
    return resultado;



}

}