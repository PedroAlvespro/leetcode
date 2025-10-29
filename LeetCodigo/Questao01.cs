public class Questao01
{
    public void MaiorDeTres(string[] args)
    {
        int num1 = 0;
        int num2 = 0;
        int num3 = 0;

        int umIgualDois = 0;
        int umIgualTres = 0;
        int doisIgualTres = 0;

        Console.WriteLine("Escreva o primeiro número");
        num1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Escreva o segundo número");
        num2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Escreva o terceiro número");
        num3 = int.Parse(Console.ReadLine());

        if (num1 == num2) umIgualDois = 1;
        if (num1 == num3) umIgualTres = 1;
        if (num2 == num3) doisIgualTres = 1;

        if (num1 > num2 && num1 > num3 && umIgualDois == 0 && umIgualTres == 0)
        {
            Console.WriteLine("O maior número é: " + num1);
        }
        else if (num2 > num1 && num2 > num3 && doisIgualTres == 0 && umIgualDois == 0)
        {
            Console.WriteLine("O maior número é: " + num2);
        }
        else if (num3 > num1 && num3 > num2 && doisIgualTres == 0 && umIgualTres == 0)
        {
            Console.WriteLine("O maior número é: " + num3);
        }
        else
        {
            Console.WriteLine("Não existe maior número, existem números iguais");
        }
    }
}