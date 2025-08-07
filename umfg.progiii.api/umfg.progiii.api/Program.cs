using Microsoft.AspNetCore.Mvc;

namespace umfg.aula.programacaoiii.api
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

           // o que consiste uma URI?
           //IP 127.0.0.2 -> DNS https://www.programacaoiii.com.br
           //Resource -> Recurso que vamos disponibilizar na nossa aplicação
           //URI junção do DNS + Resource -> https://programacaoiii.com.br/inteiros

            app.MapGet("/inteiros", (HttpContext httpContext) =>
            {
                string resultado;

                resultado = "byte -> " + byte.MinValue + " | " + byte.MaxValue + "\n";
                resultado += "short -> " + short.MinValue + " | " + short.MaxValue + "\n"; // Começa contando com valor negativo
                resultado += "ushort -> " + ushort.MinValue + " | " + ushort.MaxValue + "\n"; // Começa contando do zero e não aceita números negativos
                resultado += "int -> " + int.MinValue + " | " + int.MaxValue + "\n";
                resultado += "uint -> " + uint.MinValue + " | " + uint.MaxValue + "\n"; //U significa Uncient sem traço, não aceita negativos
                resultado += "long -> " + long.MinValue + " | " + long.MaxValue + "\n";
                resultado += "ulong -> " + ulong.MinValue + " | " + ulong.MaxValue + "\n";
                //Manipulação de String (Estou concatenando)

                //Comandos: ALT+SHIFT+SETA = Consegue selecionar mais linhas ao mesmo tempo


                return resultado;
            }); // end point que retorna os tipos inteiros

            app.MapGet("/pontos-flutuantes", (HttpContext httpContext) =>
            {
                string resultado;

                resultado = "float ->" + float.MinValue + " | " + float.MaxValue + "\n";
                resultado += "double ->" + double.MinValue + " | " + double.MaxValue + "\n";
                resultado += "decimal ->" + decimal.MinValue + " | " + decimal.MaxValue + "\n"; // Valor monetário, tem maior precisão para o monetário em relação ao float e double. Ideal para soluções monetárias abaixo do bilhão

                resultado += "teste float -> 10.10 + 20.20 == 30.30 -> " 
                                    + (Math.Round(10.10f + 20.20f, 2) == 30.30f) + "\n";

                resultado += "teste decimal -> 10.10 + 20.20 == 30.30 -> "
                                    + (10.10m + 20.20m == 30.30m) + "\n";


                return resultado;
            }); //end point que retorna tipos ponto flutuantes 

            app.MapGet("/booleanos", (HttpContext httpContext) =>
            {
                string resultado;

                resultado = "verdadeiro -> " + true;
                resultado += "falso -> " + false;

                return resultado;
            }); //end point que retorna tipos booleanos

            app.MapGet("/caracteres", (HttpContext httpContext) =>
            {
                //atribuicao de valor a um caractere
                //caractere sempre será identificado por utilizar aspas simples

                char caractere = 'J';
                
                return caractere;
            }); //end point que retorna caracteres

            string usuario = "visitante";

            app.MapGet("/strings", (HttpContext httpContext) =>
            {
                //string inicializada como nula
                string resultado;

                resultado = "teste um";


                //atribuicao de string vazia;
                resultado = "";
                resultado = string.Empty;

                //obter o valo de um caractere da string
                resultado = "teste dois";

                //obtem o valor da posicao 9 = s
                char caractere = resultado[9];

                //concatenações
                string manipulacaoUm = "resultado manipulado: " + resultado;
                string manipulacaoDois = string.Concat("resultado manipulado: ", resultado);
                
                //formatações
                string manipulacaoTres = $"valor da variável resultado = {resultado}"; // Para quando quero atribuir valores
                string manipulacaoQuatro = "Olá {0}! Agora são {1}"; // Faz parte do Format onde passo parâmetros e manipulo, altero com o Format

                resultado = string.Format(manipulacaoQuatro, usuario, DateTime.Now.ToString("HH:mm:ss"));

                return resultado;

            });

            app.MapPost("/strings", (HttpContext httpContext, [FromQuery] string valor) =>
            {
                usuario = valor;
            });
            
            app.Run();
        }
    }
}
