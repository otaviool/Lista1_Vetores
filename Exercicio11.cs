using System;

class Program
{
    static string decodificar(string fraseCodificada)
    {
        int n = fraseCodificada.Length;
        int pos = 0;
        char[] decodificar = new char[n];
        for (int i = 0; i < n; i++)
        {
            if (fraseCodificada[i] != 'p')
            {
                decodificar[pos] = fraseCodificada[i];
                pos++;
            }if (fraseCodificada[i+1]== 'A')
            {
                decodificar[pos+1] = 'A';
            }
            if (fraseCodificada[i + 1] == 'E')
            {
                decodificar[pos + 1] = 'E';
            }
            if (fraseCodificada[i + 1] == 'I')
            {
                decodificar[pos + 1] = 'I';
            }
            if (fraseCodificada[i + 1] == 'O')
            {
                decodificar[pos + 1] = 'O';
            }
            if (fraseCodificada[i + 1] == 'U')
            {
                decodificar[pos + 1] = 'U';
            }
        }
        return new string(decodificar);
    }



    public static void Main()
    {
        string frase;
        Console.WriteLine("Entre com uma frase codificada:");
        frase = Console.ReadLine();
        Console.WriteLine("Frase decodificada:" + decodificar(frase));


    }

}