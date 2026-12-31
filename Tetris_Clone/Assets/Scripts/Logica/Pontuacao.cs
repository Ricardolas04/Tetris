using System.Collections.Generic;


public class Pontuacao
{
    public int Pontos { get; private set; }
    public int LinhasLimpas { get; private set; }

    // Calculado sempre que é lido: um nível a cada 10 linhas, a começar no 1.
    public int Nivel => LinhasLimpas / 10 + 1;

    // O índice é o número de linhas limpas de uma vez.
    private static readonly int[] PontosPorLinhas = { 0, 100, 300, 500, 800 };

    private const int MaxRecordes = 5;
    private const int PontosPorBloco = 20;


    // A lista verdadeira é privada; para fora só se pode ler.
    private List<int> recordes = new List<int>();
    public IReadOnlyList<int> Recordes => recordes;

    public void AdicionarLinhas(int n)
    {
        if (n <= 0 || n >= PontosPorLinhas.Length) return;

        Pontos += PontosPorLinhas[n];
        LinhasLimpas += n;
    }

    public void AdicionarExplosao(int blocos)
    {
        Pontos += blocos * PontosPorBloco;
    }

    // No fim do jogo: junta os pontos, ordena do maior para o menor, fica com 5.
    public void AtualizarRecordes()
    {
        recordes.Add(Pontos);
        recordes.Sort();
        recordes.Reverse();

        while (recordes.Count > MaxRecordes)
        {
            recordes.RemoveAt(recordes.Count - 1);
        }
    }

    // Jogo novo: pontos e linhas a zero. Os recordes ficam.
    public void Reiniciar()
    {
        Pontos = 0;
        LinhasLimpas = 0;
    }
}