namespace MinhaBiblioteca;

public class Exercicio6
{
    static void Sorteio(int n, int encontrar)
    {
        Random rnd = new Random();
        int[] vet = new int[n];
        for (int i = 0; i < n; i++) vet[i] = rnd.Next(1, 101);

        Console.WriteLine("Vetor sorteado: " + string.Join(", ", vet));

        int pos = Array.IndexOf(vet, encontrar);
        if (pos >= 0)
            Console.WriteLine($"Número {encontrar} encontrado na posição {pos}");
        else
            Console.WriteLine($"Número {encontrar} não encontrado.");
    }
}