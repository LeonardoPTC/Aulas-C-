using Microsoft.AspNetCore.Mvc;

namespace Exerc1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();


            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();

            string nomeArmazenado = "visitante";
            app.MapPost("/nome", (HttpContext httpContext, [FromQuery] string nome) =>
            {
                nomeArmazenado = nome;
            });

            app.MapGet("/mensagem", (HttpContext httpContext) =>
            {
                return "Olá, bem-vindo à minha primeira API, " + nomeArmazenado + "!";
            });

            app.Run();
        }
    }
}
