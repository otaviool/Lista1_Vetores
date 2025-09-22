namespace MinhaBiblioteca;

public class Exercicio12
{
    static double NotaFinal(double[] notas)
    {
        var ordenadas = notas.OrderBy(x => x).ToArray();
        return ordenadas[1] + ordenadas[2] + ordenadas[3]; 
    }
}