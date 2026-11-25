using System;

public class Jogo
{
    public Tabuleiro Tabuleiro { get; private set; }
    public Peca PecaAtual { get; private set; }
    public TipoPeca ProximoTipo { get; private set; }
    public EstadoJogo Estado { get; private set; }

    // Criada uma vez só, para os recordes durarem entre jogos.
    public Pontuacao Pontuacao { get; }

    private float tempoDesdeTique;

    // Encurta 0,1 s por nível, até um mínimo de 0,1 s.
    public float IntervaloTique => Math.Max(0.1f, 1.0f - (Pontuacao.Nivel - 1) * 0.1f);

    private readonly Random aleatorio = new Random();

    public Jogo()
    {
        Pontuacao = new Pontuacao();
        Tabuleiro = new Tabuleiro();
        Estado = EstadoJogo.Menu;
    }

    // ---- Chamados pelo motor ----

    public void Iniciar()
    {
        Tabuleiro = new Tabuleiro();
        Pontuacao.Reiniciar();
        tempoDesdeTique = 0;
        ProximoTipo = SortearTipo();
        Estado = EstadoJogo.AJogar;
        GerarPeca();
    }

    // A cada frame: soma o tempo e, se passou o intervalo, a peça desce.
    public void Atualizar(float delta)
    {
        if (Estado != EstadoJogo.AJogar) return;

        tempoDesdeTique += delta;
        if (tempoDesdeTique >= IntervaloTique)
        {
            tempoDesdeTique = 0;
            TentarDescer();
        }
    }

    public void MoverEsquerda()
    {
        if (Estado != EstadoJogo.AJogar) return;
        if (Tabuleiro.Cabe(PecaAtual, -1, 0, 0)) PecaAtual.MoverX(-1);
    }

    public void MoverDireita()
    {
        if (Estado != EstadoJogo.AJogar) return;
        if (Tabuleiro.Cabe(PecaAtual, 1, 0, 0)) PecaAtual.MoverX(1);
    }

    public void Rodar()
    {
        if (Estado != EstadoJogo.AJogar) return;
        if (Tabuleiro.Cabe(PecaAtual, 0, 0, 1)) PecaAtual.Rodar();
    }

    public void DescerRapido()
    {
        if (Estado != EstadoJogo.AJogar) return;
        TentarDescer();
        tempoDesdeTique = 0;
    }

    // Desce até não caber mais.
    public void HardDrop()
    {
        if (Estado != EstadoJogo.AJogar) return;
        while (TentarDescer()) { }
    }

    public void Pausar()
    {
        if (Estado == EstadoJogo.AJogar) Estado = EstadoJogo.Pausa;
        else if (Estado == EstadoJogo.Pausa) Estado = EstadoJogo.AJogar;
    }

    // ---- Uso interno ----

    // Desce e devolve true; se não couber, a peça chegou ao fundo e devolve false.
    private bool TentarDescer()
    {
        if (Tabuleiro.Cabe(PecaAtual, 0, 1, 0))
        {
            PecaAtual.Descer();
            return true;
        }
        PecaChegouAoFundo();
        return false;
    }

    private void PecaChegouAoFundo()
    {
        Tabuleiro.Fixar(PecaAtual);
        int linhas = Tabuleiro.LimparLinhas();
        Pontuacao.AdicionarLinhas(linhas);
        GerarPeca();
    }

    // Cria a peça nova; se não couber, o jogo acaba.
    private void GerarPeca()
    {
        PecaAtual = new Peca(ProximoTipo, Tabuleiro.Largura / 2, 1);
        ProximoTipo = SortearTipo();

        if (!Tabuleiro.Cabe(PecaAtual, 0, 0, 0))
        {
            Terminar();
        }
    }

    private void Terminar()
    {
        Estado = EstadoJogo.Terminado;
        Pontuacao.AtualizarRecordes();
    }

    private TipoPeca SortearTipo()
    {
        return (TipoPeca)aleatorio.Next(7);
    }
}