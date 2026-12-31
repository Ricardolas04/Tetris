using System.Collections.Generic;

public enum TipoPeca { I, O, T, S, Z, J, L, Bomba }

public class Peca
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public int Rotacao { get; private set; }
    public TipoPeca Tipo { get; }

    // As formas das 7 peças, com cada bloco em relação ao centro (0,0).
    // O Y cresce para baixo, por isso y = -1 é a linha por cima do centro.
    private static readonly Dictionary<TipoPeca, (int x, int y)[]> Formas =
        new Dictionary<TipoPeca, (int x, int y)[]>
    {
        { TipoPeca.I, new[] { (-1, 0), (0, 0), (1, 0), (2, 0) } },
        { TipoPeca.O, new[] { (0, 0), (1, 0), (0, -1), (1, -1) } },
        { TipoPeca.T, new[] { (0, 0), (-1, 0), (1, 0), (0, -1) } },
        { TipoPeca.S, new[] { (0, 0), (-1, 0), (0, -1), (1, -1) } },
        { TipoPeca.Z, new[] { (0, 0), (1, 0), (0, -1), (-1, -1) } },
        { TipoPeca.J, new[] { (0, 0), (-1, 0), (1, 0), (-1, -1) } },
        { TipoPeca.L, new[] { (0, 0), (-1, 0), (1, 0), (1, -1) } },
        { TipoPeca.Bomba, new[] { (0, 0) } },
    };

    public Peca(TipoPeca tipo, int x, int y)
    {
        Tipo = tipo;
        X = x;
        Y = y;
        Rotacao = 0;
    }

    // Anda uma casa: -1 para a esquerda, +1 para a direita.
    public void MoverX(int direcao)
    {
        X += direcao;
    }

    // Desce uma linha (o Y cresce para baixo).
    public void Descer()
    {
        Y += 1;
    }

    // Roda 90°. Depois da rotação 3 volta à 0.
    public void Rodar()
    {
        Rotacao += 1;
        if (Rotacao == 4)
            Rotacao = 0;
    }

    // Devolve as 4 posições que a peça ocuparia se fosse deslocada (dx, dy)
    // e rodada dRotacao vezes. Não altera a peça.
    public (int x, int y)[] ObterBlocos(int dx, int dy, int dRotacao)
    {
        var forma = Formas[Tipo];
        var resultado = new (int x, int y)[forma.Length];

        // O quadrado (O) não roda: fica igual em todas as rotações.
        int rotacao = Tipo == TipoPeca.O ? 0 : (Rotacao + dRotacao) % 4;

        for (int i = 0; i < forma.Length; i++)
        {
            int bx = forma[i].x;
            int by = forma[i].y;

            // Roda 90° tantas vezes quanto a rotação: (x, y) passa a (-y, x).
            for (int r = 0; r < rotacao; r++)
            {
                int antigoX = bx;
                bx = -by;
                by = antigoX;
            }

            // Soma a posição da peça, o deslocamento e o bloco da forma.
            resultado[i] = (X + dx + bx, Y + dy + by);
        }
        return resultado;
    }
}