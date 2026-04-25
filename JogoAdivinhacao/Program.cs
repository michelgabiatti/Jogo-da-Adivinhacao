
using System.Security.Cryptography;


class Program
{
    static int pontos;
    static void Main(string[] args)
    {
        while (true)
        {
            pontos = 1000;
            int?[] memoriaNumeros = null;
            string opcaoDificuldade = ValidarOpcaoDificuldade();

            string[] conficuracoes = Configuracoes(opcaoDificuldade);
            int tentativas = Convert.ToInt32(conficuracoes[0]);
            int qtdDigitos = Convert.ToInt32(conficuracoes[1]);
            string dificuldade = conficuracoes[2];

            memoriaNumeros = new int?[tentativas];
            int numeroAleatorio = RandomNumberGenerator.GetInt32(1, qtdDigitos + 1);

            bool acertou = ExecutarPartida(dificuldade, tentativas, qtdDigitos, numeroAleatorio, memoriaNumeros);

            if (!acertou && pontos == -1)
                continue;

            if (!acertou)
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine("Voce perdeu, tente de novo");
                Console.WriteLine("---------------------------");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine("Voce acertou o numero!!!");
                Console.WriteLine($"Sua pontuacao foi de {pontos}");
                Console.WriteLine("---------------------------");
                Console.ReadLine();
            }
        }
    }
    static string? ExibirOpcaoDificuldade()
    {
        //Console.Clear();
        Console.WriteLine("---------------------------");
        Console.WriteLine("Escolha a dificuldade");
        Console.WriteLine("---------------------------");
        Console.WriteLine("1 - Facil: ");
        Console.WriteLine("2 - Medio: ");
        Console.WriteLine("3 - Dificil: ");
        Console.WriteLine("---------------------------");
        string opcaoDificuldade = Console.ReadLine() ?? string.Empty;
        //Console.Clear();

        return opcaoDificuldade;
    }
    static string[] Configuracoes(string opcaoDificuldade)
    {
        string tentativas = string.Empty;
        string qtdDigitos = string.Empty;
        string dificuldade = string.Empty;

        if (opcaoDificuldade == "1")
        {
            tentativas = "10";
            qtdDigitos = "20";
            dificuldade = "facil";
        }
        else if (opcaoDificuldade == "2")
        {
            tentativas = "5";
            qtdDigitos = "50";
            dificuldade = "medio";
        }
        else if (opcaoDificuldade == "3")
        {
            tentativas = "3";
            qtdDigitos = "100";
            dificuldade = "dificil";
        }
        string[] valores = [tentativas, qtdDigitos, dificuldade];

        return valores;
    }
    static bool ExecutarPartida(string dificuldade, int tentativas, int qtdDigitos, int numeroAleatorio, int?[] memoriaNumeros)
    {
        for (int i = 0; i < tentativas; i++)
        {
            int numeroEscolhido = ObterNumero(tentativas, dificuldade, qtdDigitos, i, memoriaNumeros);

            if (numeroEscolhido == -1)
            {
                pontos = -1;
                return false;
            }


            //Serve unicamente para executar o metodo pois o metodo altera a variavel global "pontos"
            CaucPontos(numeroAleatorio, numeroEscolhido);

            if (numeroEscolhido == numeroAleatorio)
                return true;

            else if (numeroEscolhido > numeroAleatorio)
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine("Numero aleatorio é MENOR que o numero escolhido");
                Console.WriteLine("---------------------------");
                Console.ReadLine();
                //Console.Clear();
            }
            else
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine("Numero aleatorio é MAIOR que o numero escolhido");
                Console.WriteLine("---------------------------");
                Console.ReadLine();
                //Console.Clear();
            }
        }
        return false;
    }
    static void CaucPontos(int numeroAleatorio, int numeroEscolhido)
    {
        double caucPontos = numeroAleatorio - numeroEscolhido;
        caucPontos = Math.Pow(caucPontos, 2);
        caucPontos = Math.Sqrt(caucPontos);
        if (pontos > 0)
        {
            if (caucPontos > 10)
            {
                pontos -= 100;
            }
            else if (caucPontos >= 5)
            {
                pontos -= 50;
            }
            else if (caucPontos >= 1)
            {
                pontos -= 20;
            }
        }
        else
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine("ERRO ERRO ERRO ERRO ERRO ERRO");
            Console.WriteLine("---------------------------");
            Console.ReadLine();
            Environment.Exit(0);
        }
    }
    static int ObterNumero(int tentativas, string dificuldade, int qtdDigitos, int i, int?[] memoriaNumeros)
    {
        Console.WriteLine("---------------------------");
        Console.WriteLine("Jogo da Adivinhação");
        Console.WriteLine($"[{dificuldade}] {tentativas} tentativas numeros de 1 a {qtdDigitos}");
        Console.WriteLine("---------------------------");
        Console.WriteLine($"TENTATIVA {i + 1}");
        Console.WriteLine("Digite um numero inteiro: ");
        Console.WriteLine("Digite S para sair: ");
        Console.WriteLine("---------------------------");
        string? opcao = Console.ReadLine();
        string definido = opcao.ToUpper();

        if (definido == "S")
            return -1;

        return validarNumero(tentativas, i, definido, qtdDigitos, memoriaNumeros);
    }
    static int validarNumero(int tentativas, int i, string definido, int qtdDigitos, int?[] memoriaNumeros)
    {
        int numeroEscolhido;

        do//confere toda vez se continua sendo um numero
        {
            //defini que de fato e um numero
            while (!int.TryParse(definido, out numeroEscolhido))
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine("E necessario que seja um numero");
                Console.WriteLine("---------------------------");
                Console.WriteLine("Digite um numero");
                Console.WriteLine("---------------------------");
                definido = Console.ReadLine();
            }

            while (numeroEscolhido < 1 || numeroEscolhido > qtdDigitos)
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine($"O numero pode ser no maximo {qtdDigitos} e no minimo 1");
                Console.WriteLine("---------------------------");
                Console.WriteLine("Digite outro numero");
                Console.WriteLine("---------------------------");
                definido = Console.ReadLine();
            }

            //dupla funcao valida na memoria | deposita na memoria
            for (int m = 0; m < i; m++)
            {
                if (numeroEscolhido == memoriaNumeros[m])
                {
                    Console.WriteLine("---------------------------");
                    Console.WriteLine("Voce ja digitou esse numero");
                    Console.WriteLine("---------------------------");
                    Console.WriteLine("Digite outro numero");
                    Console.WriteLine("---------------------------");
                    definido = Console.ReadLine();
                }
            }
        } while (!int.TryParse(definido, out numeroEscolhido));
        memoriaNumeros[i] = numeroEscolhido;

        return numeroEscolhido;
    }
    static string ValidarOpcaoDificuldade()
    {
        string opcaoEscolhida = ExibirOpcaoDificuldade();
        while (string.IsNullOrEmpty(opcaoEscolhida))
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine("ERRO ERRO ERRO ERRO ERRO ERRO");
            Console.WriteLine("---------------------------");
            Console.ReadLine();
            opcaoEscolhida = ExibirOpcaoDificuldade();
        }
        ;
        return opcaoEscolhida;
    }
}
