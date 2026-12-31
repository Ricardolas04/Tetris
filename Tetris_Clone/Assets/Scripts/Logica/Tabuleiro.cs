public class Tabuleiro
{
    public int Largura { get; }
    public int Altura { get; }

    // Cada célula guarda o tipo da peça que lá ficou, ou null se estiver vazia.
    // Lê-se como grelha[x, y]. A linha 0 é a de cima.
    private TipoPeca?[,] grelha;

    public Tabuleiro(int largura = 10, int altura = 20)
    {
        Largura = largura;
        Altura = altura;
        grelha = new TipoPeca?[largura, altura];
    }

    // Diz se a peça cabe naquela posição hipotética. Não mexe na peça.
    public bool Cabe(Peca peca, int dx, int dy, int dRotacao)
    {
        foreach (var bloco in peca.ObterBlocos(dx, dy, dRotacao))
        {
            if (bloco.x < 0 || bloco.x >= Largura) return false;
            if (bloco.y < 0 || bloco.y >= Altura) return false;
            if (grelha[bloco.x, bloco.y] != null) return false;
        }
        return true;
    }

    // Escreve os 4 blocos da peça na grelha.
    public void Fixar(Peca peca)
    {
        foreach (var bloco in peca.ObterBlocos(0, 0, 0))
        {
            grelha[bloco.x, bloco.y] = peca.Tipo;
        }
    }

    // Apaga as linhas cheias, faz descer as de cima e devolve quantas apagou.
    public int LimparLinhas()
    {
        int limpas = 0;
        for (int y = Altura - 1; y >= 0; y--)
        {
            if (LinhaCheia(y))
            {
                DescerLinhasAcimaDe(y);
                limpas++;
                y++; // volta a verificar esta linha, que agora tem o conteúdo da de cima
            }
        }
        return limpas;
    }

    // Apaga os blocos num quadrado à volta de (cx, cy) e devolve quantos apagou.
    // raio 1 = 3x3, raio 2 = 5x5, raio 3 = 7x7.
    public int Explodir(int cx, int cy, int raio)
    {
        int apagados = 0;

        for (int x = cx - raio; x <= cx + raio; x++)
        {
            for (int y = cy - raio; y <= cy + raio; y++)
            {
                // Ignora as células fora do tabuleiro.
                if (x < 0 || x >= Largura || y < 0 || y >= Altura) continue;

                if (grelha[x, y] != null)
                {
                    grelha[x, y] = null;
                    apagados++;
                }
            }
        }
        return apagados;
    }

    public bool EstaOcupada(int x, int y)
    {
        return grelha[x, y] != null;
    }

    // Deixa o motor saber que tipo de peça está numa célula (para a cor).
    public TipoPeca? ObterCelula(int x, int y)
    {
        return grelha[x, y];
    }

    private bool LinhaCheia(int y)
    {
        for (int x = 0; x < Largura; x++)
        {
            if (grelha[x, y] == null) return false;
        }
        return true;
    }

    // Cada linha acima recebe o conteúdo da de cima. O topo fica vazio.
    private void DescerLinhasAcimaDe(int linha)
    {
        for (int y = linha; y > 0; y--)
        {
            for (int x = 0; x < Largura; x++)
            {
                grelha[x, y] = grelha[x, y - 1];
            }
        }
        for (int x = 0; x < Largura; x++)
        {
            grelha[x, 0] = null;
        }
    }
}