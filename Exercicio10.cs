namespace MinhaBiblioteca;

public class Exercicio10
{
    static void LancamentosDado(int[] lancamentos)
    {
        for (int cara = 1; cara <= 6; cara++)
        {
            int qtd = lancamentos.Count(x => x == cara);
            Console.WriteLine($"Cara {cara}: {qtd} ocorrências");
        }
    }
}
