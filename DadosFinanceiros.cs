using System;
using System.Collections.Generic;
using System.Linq;

namespace Projeto2
{
    public class DadosFinanceiros
    {
        public int Executar()
        {
            Console.Write("Digite a quantidade de despesas: ");
            if (!int.TryParse(Console.ReadLine(), out int quantidade) || quantidade <= 0)
            {
                Console.WriteLine("Quantidade inválida.");
                return 0;
            }

            List<int> despesas = new List<int>();

            for (int i = 0; i < quantidade; i++)
            {
                Console.Write($"Despesa #{i + 1}: ");
                if (int.TryParse(Console.ReadLine(), out int valor))
                {
                    despesas.Add(valor);
                }
                else
                {
                    Console.WriteLine("Valor inválido. Despesa ignorada.");
                }
            }

            var despesasValidas = despesas.Where(d => d > 0).ToList();

            Console.WriteLine("\nDespesas válidas:");
            foreach (int valor in despesasValidas)
            {
                Console.WriteLine($"R$ {valor}");
            }

            return despesasValidas.Sum(); // ✅ Retorna sempre um int
        }
    }

}
