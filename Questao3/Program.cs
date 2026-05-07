using System.Text.RegularExpressions;

namespace NormalizadorTexto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Digite um texto gritado (ex: O que???!!!!! Não acredito!!!) ou 'sair' para encerrar:");
                string? textoGritado = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(textoGritado))
                {
                    Console.WriteLine("Entrada inválida. Tente novamente.\n");
                    continue;
                }

                if (textoGritado.ToLower() == "sair")
                    break;

                string textoNormalizado = NormalizarTexto(textoGritado);
                Console.WriteLine("Texto normalizado: " + textoNormalizado + "\n");
            }

            Console.WriteLine("Programa encerrado.");
        }
        static string NormalizarTexto(string texto)
        {
            texto = Regex.Replace(texto, @"\?{2,}", "?");

            texto = Regex.Replace(texto, @"!{2,}", "!");

            texto = Regex.Replace(texto, @"(\?+!+|!+\?+)", "?!");

            return texto;
        }

    }
}