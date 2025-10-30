using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCodigoNivel1
{
    class Program
    {
        static void Main(string[] args)
        {
            //Questao02 questao = new Questao02();
            //questao.VerificaPalindromo();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();

            string word1 = "olá";
            string word2 = "Adeus";

            string wordC = word1.ToLower();
            string wordC2 = word2.ToLower();

            int heigth = 0;
            int heigh2 = 0;

            if (wordC.Length > wordC2.Length) heigth = wordC.Length;
            if (wordC.Length < wordC2.Length)
            {
                heigh2 = wordC2.Length;
            }
            else 
            {
            }

            }
        }
}

