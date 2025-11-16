using System;


    
    class Jogador
    {
        public string Nome { get; set; }
        public string Escolha { get; set; }
    }

    class Player : Jogador
    {
        public void Escolher()
        {
            Console.WriteLine("Escolha entre Pedra, Papel ou Tesoura:");
            Escolha = Console.ReadLine();
        }
    }

    class PC : Jogador
    {
        Random rnd = new Random();

        public void Sortear()
        {
            string[] opcoes = { "pedra", "papel", "tesoura" };
            Escolha = opcoes[rnd.Next(3)];
        }
    }

    class Joguinho
    {
        public void Vitoria(string jogador, string computador)
        {
            Console.WriteLine($"Você venceu!");
        }

        public void Derrota(string jogador, string computador)
        {
            Console.WriteLine($"Você perdeu!");
        }

        public void Iniciar()
        {
            Player jogador = new Player { Nome = "Você" };
            PC computa = new PC { Nome = "Computador" };

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"\n=== RODADA {i} ===");

                jogador.Escolher();
                computa.Sortear();

                Console.WriteLine($"Computador escolheu: {computa.Escolha}");

                if (jogador.Escolha == computa.Escolha)
                {
                    Console.WriteLine("Empate!");
                }
                else if (
                    (jogador.Escolha == "pedra" && computa.Escolha == "tesoura") ||
                    (jogador.Escolha == "papel" && computa.Escolha == "pedra") ||
                    (jogador.Escolha == "tesoura" && computa.Escolha == "papel")
                )
                {
                    Vitoria(jogador.Escolha, computa.Escolha);
                }
                else
                {
                    Derrota(jogador.Escolha, computa.Escolha);
                }
            }

            Console.WriteLine("\nFim do jogo!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Joguinho jogo = new Joguinho();
            jogo.Iniciar();
        }
    }
