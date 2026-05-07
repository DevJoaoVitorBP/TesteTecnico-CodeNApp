namespace SequenciaElementos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Informe a quantidade de elementos ou 'sair' para encerrar: ");

                string? valorInformado = Console.ReadLine();
                if (valorInformado?.ToLower() == "sair")
                    break;

                if (!int.TryParse(valorInformado, out int quantidade) || quantidade <= 0)
                {
                    Console.WriteLine("\nDigite um número inteiro positivo.\n");
                    continue;
                }

                ExibirFibonacci(quantidade);

                Console.WriteLine("\nSequência de Fibonacci exibida com sucesso.\n");
            }

            Console.WriteLine("\nPrograma encerrado.");
        }

        static void ExibirFibonacci(int quantidade)
        {
            int valorAtual = 0;
            int proximoValor = 1;

            for (int i = 0; i < quantidade; i++)
            {
                Console.Write(valorAtual + " ");

                int soma = valorAtual + proximoValor;
                valorAtual = proximoValor;
                proximoValor = soma;
            }
        }
    }
}