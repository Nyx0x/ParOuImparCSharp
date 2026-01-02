// Importando as ferramentas básicas do sistema
using System;

namespace DesafioParOuImpar
{
    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Iniciando contagem de pares...");

            for (int i = 1; i <= 100; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine($"O número {i} é Par.");
                }
            }
            Console.WriteLine("Fim do programa!");
                }
            }
        }
    