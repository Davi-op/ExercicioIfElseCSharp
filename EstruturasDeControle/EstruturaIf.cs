using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturasDeControle {
    internal class EstruturaIf {
        public static void Executar() {
            /*Console.WriteLine("Qual é a sua idade?: ");
            int idade = int.Parse(Console.ReadLine());

            if (idade >= 18) {
                Console.WriteLine("Posso ser preso!");
            } else {
                Console.WriteLine("Vou para o reformatório!");
            }*/

            Console.WriteLine("Digite sua primeira nota para calcular a média: ");
            double n1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite sua segunda nota: ");
            double n2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite sua terceira nota: ");
            double n3 = double.Parse(Console.ReadLine());

            double media = (n1 + n2 + n3) / 3;

            if (media >= 7) {
                Console.WriteLine($"Você foi aprovado(a) com a média de {media:F1}, parabéns!!");
            } else if(media >= 5 ) {
                Console.WriteLine($"Você está de recuperação com a média de {media:F}");
            }
            else {
                Console.WriteLine($"Você foi reprovado(a) com a média de {media:F1} ");
            }
        }
    } 
}
