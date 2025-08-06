using System;
using Projeto2;
public class Programa
    {
        public static void Main()
        {
            DadosFinanceiros financas = new DadosFinanceiros();
            int total = financas.Executar();
            Console.WriteLine($"\nTotal de despesas válidas: R$ {total}");
        }
    }







