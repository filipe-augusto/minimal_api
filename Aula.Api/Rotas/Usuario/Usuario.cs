using System.Text.Json;

public static class Usuario
{
    public static void RotasUsuario(this WebApplication app)
    {
// app.MapGet("/", (ILogger<Program> looger) =>
// {
//     looger.LogInformation("entrando  no metodo");
//     return "Olá Mundo!";
// });

        app.MapPost("/inserir-usuario", (UsuarioDTO usuario) =>
{
    return $"{usuario.Nome} - {usuario.Idade}";
}).WithTags("Usuario");

        app.MapGet("/retorna-usuario-1", () =>
        {
            var usuario = new UsuarioDTO
            {
            Nome = "Filipe",
            Idade = 33
            };
            return usuario;                     
        }).WithTags("Usuario");

           app.MapGet("/retorna-usuario-2", () =>
        {
            var usuario = new UsuarioDTO
            {
            Nome = "Filipe",
            Idade = 33
            };
            return Results.Json(usuario);                     
        }).WithTags("Usuario");

           app.MapGet("/retorna-usuario-3", () =>
        {
            var usuario = new UsuarioDTO
            {
            Nome = "Filipe",
            Idade = 33
            };
            return Results.Json(usuario, 
            new System.Text.Json.JsonSerializerOptions{
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase});                     
        }).WithTags("Usuario");

                 app.MapGet("/retorna-usuario-4", () =>
        {
            var usuario = new UsuarioDTO
            {
            Nome = "Filipe",
            Idade = 33
            };
            return Results.Json(usuario, new System.Text.Json.JsonSerializerOptions{PropertyNamingPolicy = JsonNamingPolicy.KebabCaseUpper});                     
        }).WithTags("Usuario");;

        app.MapGet("/seleciona-usuario", (int id) =>
        {
            try
            {
if(id ==2) return Results.NotFound("Usuario não encontrado.");
else if(id ==3) return Results.NoContent();
else if (id==4) return Results.BadRequest("Requisição invalida");
else if (id == 5) return Results.Ok("Usuario selecionado com sucesso!");
  

                throw new Exception("erro ao selecioinar o usuario.");
            }     catch(Exception ex)
            {
                return Results.Problem(ex.Message);
            }

        }).WithTags("Usuario");

    }
    
}

