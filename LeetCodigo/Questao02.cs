using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
        //funciona apenas para palavras sem espaços e sem caracteres especiais
        static bool EhPalindromo(string palavra)
            {
                string palavraNormalizada = palavra.ToUpper();
                int inicio = 0;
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
        static bool EhPalindromo2(string s)
        {
            if (string.IsNullOrEmpty(s))
                return true;

            s = s.ToLower();

            s = Regex.Replace(s, "[^a-z0-9]", "");

            string reverso = new string(s.Reverse().ToArray());
            return s == reverso;
        }

        }
    }

