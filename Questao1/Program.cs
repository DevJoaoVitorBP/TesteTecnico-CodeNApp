namespace Palíndromo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Program program = new Program();
            Console.WriteLine("Informe o texto para verificar se é palíndromo:");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Texto inválido.");
                return;
            }

            Console.WriteLine("É um palíndromo? " + program.ValidarPalindromo(input));
        }

        public bool ValidarPalindromo(string texto)
        {
            string textoTratado = TratarTexto(texto);

            int indiceEsquerdo = 0;
            int indiceDireito = textoTratado.Length - 1;

            while (indiceEsquerdo < indiceDireito)
            {
                if (textoTratado[indiceEsquerdo] != textoTratado[indiceDireito])
                {
                    return false;
                }

                indiceEsquerdo++;
                indiceDireito--;
            }

            return true;
        }

        public string TratarTexto(string texto)
        {
            return texto
                .Replace(" ", "")
                .Replace("-", "")
                .Replace(",", "")
                .Replace(":", "")
                .Replace(";", "")
                .Replace(".", "")
                .Replace("!", "")
                .Replace("?", "")
                .Replace("á", "a")
                .Replace("é", "e")
                .Replace("í", "i")
                .Replace("ó", "o")
                .Replace("ú", "u")
                .Replace("ã", "a")
                .Replace("õ", "o")
                .Replace("â", "a")
                .Replace("ê", "e")
                .Replace("î", "i")
                .Replace("ô", "o")
                .Replace("û", "u")
                .ToLower();
        }
    }
}
