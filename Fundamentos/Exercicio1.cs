using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos {
    internal class Exercicio1 {
        public static void Executar() {
            Console.WriteLine("Qual seu nome?: ");
            string nomeJogador = Console.ReadLine();

            Console.WriteLine("Qual sua idade?: ");
            int IdadeJogador = int.Parse(Console.ReadLine());

            Console.WriteLine("Qual o número de sua camiseta?: ");
            int NumeroCamiseta = int.Parse(Console.ReadLine());

            Console.WriteLine("Qual seu salário mensal?: ");
            int SalarioJogador = int.Parse(Console.ReadLine());

            Console.WriteLine("Qual a quantidade de gols marcados por você na temporada?: ");
            int GolsMarcadosJogador = int.Parse(Console.ReadLine());

            Console.WriteLine("Qual sua data de nascimento?: ");
            DateOnly DataNascimentoJogador = DateOnly.Parse(Console.ReadLine());

            const byte numeroJogadores = 26;

            Console.WriteLine($"Seu nome é {nomeJogador} , sua idade é {IdadeJogador} , o número da sua camiseta é {NumeroCamiseta}, seu salário é de {SalarioJogador} , você tem {GolsMarcadosJogador} gols marcados , e você nasceu em {DataNascimentoJogador}");
           



        }

    }
}
