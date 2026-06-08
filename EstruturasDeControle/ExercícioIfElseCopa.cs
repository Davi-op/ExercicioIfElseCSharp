using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle {
    internal class ExercícioIfElseCopa {
        public static void Executar() {


            /* 1-CLASSIFICAÇÃO DO JOAGADOR:
            Console.WriteLine("Quantos gols você marcou?: ");
            int golsMarcadosPeneira = int.Parse(Console.ReadLine());

            if (golsMarcadosPeneira >= 0 &&  golsMarcadosPeneira <= 4) {
                Console.WriteLine(" Você não foi classificado");
            }else if (golsMarcadosPeneira >= 5 && golsMarcadosPeneira <= 9) {
                Console.WriteLine("Você será reserva");
            } else {
                Console.WriteLine("Você será titular");
            } */


            /* 2-ELE PODE JOGAR?: 
            Console.WriteLine("Qual é a sua idade?: ");
            int idade = int.Parse(Console.ReadLine());

            Console.WriteLine("Tem alguma lesão?(sim/não): ");
            string lesao = Console.ReadLine();

            if (idade < 18 || idade > 40) {
                Console.WriteLine("Você não tem idade para jogar");
            }else if (idade >= 18 && idade <= 40 && lesao == "não") {
                Console.WriteLine("Você pode jogar");
            }else if (idade >= 18 && idade <= 40 && lesao == "sim") {
                Console.WriteLine("Você ficará no aguardo até a recuperação");
            } else {
                Console.WriteLine("Dados inválidos");
            } */


            /* 3-VENDA DE INGRESSOS:
            Console.WriteLine("Qual seu nome?: ");
            string nome = Console.ReadLine();

            Console.WriteLine("Quantos ingressos você irá querer?: ");
            double ingressos = double.Parse(Console.ReadLine());

            double precoNormal = ingressos * 120;

            double valorinicialdesconto = (precoNormal * 0.10);

            double descontofinal = precoNormal - valorinicialdesconto;

            if (ingressos < 5) {
                Console.WriteLine($"Sem desconto o valor total foi de R${precoNormal:F1}");
            } else {
                Console.WriteLine($"Valor total foi de R${precoNormal:F1}, pelo desconto de R${valorinicialdesconto:F1} , ficou R${descontofinal:F1} ");
            } */

            /* 4-FASE DA COMPETIÇÃO (IF ELSE ALINHADO):
            Console.WriteLine("Quantos pontos sua equipe fez?: ");
            double pontos = double.Parse(Console.ReadLine());

            Console.WriteLine("Qual foi o saldo de gols da sua equipe?: ");
            double saldoDeGols = double.Parse(Console.ReadLine());

            if (pontos >= 7) {
                Console.WriteLine("Sua equipe foi classificada direta, parabéns!!");
            }else if (pontos >= 0 && pontos <= 3) {
                Console.WriteLine("Sua equipe foi desclassificada");
            }else if (pontos >= 4 && pontos <= 6 && saldoDeGols > 3) {
                Console.WriteLine("Sua equipe foi classificada, parabéns!!");
                
            }else if (pontos >= 4 && pontos <= 6 && saldoDeGols < 3) {
                Console.WriteLine("Sua equipe foi para a repescagem");
            } else {
                Console.WriteLine("Pontos ou saldo inválidos");
            } */

            /* 5-CHUTE AO GOL:
            Console.WriteLine("Quantos chutes ao gol você deu?: ");
            double chutesAoGol = double.Parse(Console.ReadLine());

            Console.WriteLine("Quantos gols você marcou?: ");
            double golsMarcados = double.Parse(Console.ReadLine());

            double aproveitamento = golsMarcados / chutesAoGol * 100;

            if (aproveitamento < 20) {
                Console.WriteLine($"Você teve um aproveitamento de {aproveitamento:F1}% , considerado ruim ");
            }else if (aproveitamento >= 20 &&  aproveitamento <= 50) {
                Console.WriteLine($"Você teve um aproveitamento de {aproveitamento:F1}%, considerado bom");
            }else if (aproveitamento > 50) {
                Console.WriteLine($"Você teve um aproveitamento de {aproveitamento:F1}%, considerado excelente, muito bem!");
            } */


        }
    }
}
