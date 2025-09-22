using System;
public class Exercicio5
{
    static void main()
    {
        Console.WriteLine("Digite a sequência de DNA ");
        string dna = Console.ReadLine().ToUpper();

        char[] complementar = new char[dna.Length];

        for (int i = 0; i < dna.Length; i++)
        {
            switch (dna[i])
            {
                case 'A':
                    complementar[i] = 'T';
                    break;
                case 'T':
                    complementar[i] = 'A';
                    break;
                case 'C':
                    complementar[i] = 'G';
                    break;
                case 'G':
                    complementar[i] = 'C';
                    break;
                default:
          
                    return;
            }
        }

        string fitaComplementar = new string(complementar);
        Console.WriteLine("Fita complementar: " + fitaComplementar);
    }
}