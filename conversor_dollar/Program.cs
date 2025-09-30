using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Proxies;
using System.Text;
using System.Threading.Tasks;

namespace conversor_dolar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1 - passo = variaveis
            float CotacaoDolar, QtDolar, TotalReais;

            // 2 - passo = Valores de entrada
            Console.WriteLine("Bem-vendo ao conversor de Dolares para Reais");

            Console.WriteLine("Digite a cotação atual do dolar: ");
            CotacaoDolar = float.Parse(Console.ReadLine());

            Console.WriteLine("Digite a quantia a ser convertida: ");
            QtDolar = float.Parse(Console.ReadLine());

            // 3 - passo = processamento

            TotalReais = QtDolar * CotacaoDolar;

            // 4 - passo = Saida

            Console.WriteLine($"O valor Convertido é: R$ {TotalReais}");

            Console.WriteLine("Digite a tecla (enter)");
            Console.ReadKey();
        }
    }
}
