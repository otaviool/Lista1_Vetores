namespace MinhaBiblioteca;

public class Exercicio7
{
    static int[] MultVetores(int[] v1, int[] v2)
    {
        int[] res = new int[v1.Length];
        for (int i = 0; i < v1.Length; i++) res[i] = v1[i] * v2[i];
        return res;
    }
}