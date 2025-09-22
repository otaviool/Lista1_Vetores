namespace MinhaBiblioteca;

public class Exercicio8
{
    static int ContOcorrencias(int[] vet, int val)
    {
        return vet.Count(x => x == val);
    }

}