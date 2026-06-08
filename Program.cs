using System;
using System.Collections.Generic;
using CursoCSharp.Fundamentos;
using CursoCSharp.EstruturasDeControle;
namespace CursoCSharp {
    class Program {
        static void Main(string[] args) {
            var central = new CentralDeExercicios(new Dictionary<string, Action>() {
                //{"Primeiro Programa - Fundamentos", PrimeiroPrograma.Executar},
                {"VariaveisEConstantes - Fundamentos", VariaveisEConstantes.Executar },
                {"Notação Ponto - Fundamentos", NotacaoPonto.Executar },
                {"Lendo Dados - Fundamentos" , LendoDados.Executar },
                {"Exercício1 - Fundamentos" , Exercicio1.Executar },
                {"Operações Aritméticas - Fundamentos" , OperadoresAritmeticos.Executar},
                {"Estrutura if - Estruturas de Controle" , EstruturaIf.Executar },
                {"Exercício if/else(CopaDoMundo) - Estruturas de Controle" , ExercícioIfElseCopa.Executar },
                {"Estrutura Switch - Estruturas de Controle" , EstruturaSwitch.Executar },
                {"Estrutura de Repetição - Estruturas de Controle" , EstruturasDeRepeticao.Executar }
            });

            central.SelecionarEExecutar();
        }
    }
}
