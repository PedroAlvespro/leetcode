using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCodigoNivel1
{
    public class Questao02
    {
      
            public void VerificaPalindromo()
            {
                string[] palindromo = { "OCO" };
                string[] teste = { "JUBILEU" };

                string[] reverso = new string[palindromo.Length];


                //Verificar se a primeira letra é igual a ultima letra, e se a segunda letra é igual a antepenultima e etc...
                foreach (string palavra in palindromo)
                {
                    if (EhPalindromo(palavra))
                    {
                        Console.WriteLine($"'{palavra}' É um palíndromo");
                    }
                    else
                    {
                        Console.WriteLine($"'{palavra}' NÃO é um palíndromo");
                    }
                }
                Console.WriteLine("\nVerificando palavras de teste:");

                foreach (string palavra in teste)
                {
                    if (EhPalindromo(palavra))
                    {
                        Console.WriteLine($"'{palavra}' É um palíndromo");
                    }
                    else
                    {
                        Console.WriteLine($"'{palavra}' NÃO é um palíndromo");
                    }
                }
            }

            static bool EhPalindromo(string palavra)
            {
                string palavraNormalizada = palavra.ToUpper();
                int inicio = 0;
            // esse - 1 é para ajustar o índice, pois o índice começa em 0, logo as palavras começam a ser idexadas a partir do 0.
            int fim = palavraNormalizada.Length - 1;

                while (inicio < fim)
                {
                    if (palavraNormalizada[inicio] != palavraNormalizada[fim])
                    {
                        return false;
                    }
                    inicio++;
                    fim--;
                }
                return true;

            }

        }
    }

