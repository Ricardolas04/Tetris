using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;

// Testes Edit Mode para os scripts fornecidos.
// Não é necessário abrir uma cena nem executar o jogo.

public class TestesPeca
{
    [TestCase(TipoPeca.I, 4)]
    [TestCase(TipoPeca.O, 4)]
    [TestCase(TipoPeca.T, 4)]
    [TestCase(TipoPeca.S, 4)]
    [TestCase(TipoPeca.Z, 4)]
    [TestCase(TipoPeca.J, 4)]
    [TestCase(TipoPeca.L, 4)]
    [TestCase(TipoPeca.Bomba, 1)]
    public void ObterBlocos_DevolveNumeroCorreto(TipoPeca tipo, int esperado)
    {
        var peca = new Peca(tipo, 5, 5);
        var blocos = peca.ObterBlocos(0, 0, 0);

        Assert.That(blocos.Length, Is.EqualTo(esperado));
        Assert.That(new HashSet<(int x, int y)>(blocos).Count, Is.EqualTo(esperado));
    }

    [Test]
    public void MoverX_E_Descer_AtualizamPosicao()
    {
        var peca = new Peca(TipoPeca.T, 5, 1);

        peca.MoverX(-1);
        Assert.That(peca.X, Is.EqualTo(4));

        peca.MoverX(1);
        peca.Descer();

        Assert.That(peca.X, Is.EqualTo(5));
        Assert.That(peca.Y, Is.EqualTo(2));
    }

    [Test]
    public void Rodar_AlteraOrientacaoDaPeca()
    {
        var peca = new Peca(TipoPeca.I, 5, 5);

        peca.Rodar();

        Assert.That(peca.Rotacao, Is.EqualTo(1));
        CollectionAssert.AreEquivalent(
            new[] { (5, 4), (5, 5), (5, 6), (5, 7) },
            peca.ObterBlocos(0, 0, 0));
    }

    [Test]
    public void QuatroRotacoes_RepoemFormaInicial()
    {
        var peca = new Peca(TipoPeca.T, 5, 5);
        var inicial = peca.ObterBlocos(0, 0, 0);

        for (int i = 0; i < 4; i++) peca.Rodar();

        Assert.That(peca.Rotacao, Is.EqualTo(0));
        CollectionAssert.AreEquivalent(inicial, peca.ObterBlocos(0, 0, 0));
    }

    [Test]
    public void PecaO_MantemFormaAoRodar()
    {
        var peca = new Peca(TipoPeca.O, 5, 5);
        var inicial = peca.ObterBlocos(0, 0, 0);

        for (int i = 0; i < 4; i++)
        {
            peca.Rodar();
            CollectionAssert.AreEquivalent(inicial, peca.ObterBlocos(0, 0, 0));
        }
    }

    [Test]
    public void ObterBlocos_SimulaTransformacaoSemAlterarPeca()
    {
        var peca = new Peca(TipoPeca.I, 4, 5);

        var blocos = peca.ObterBlocos(1, 2, 1);

        CollectionAssert.AreEquivalent(
            new[] { (5, 6), (5, 7), (5, 8), (5, 9) }, blocos);
        Assert.That(peca.X, Is.EqualTo(4));
        Assert.That(peca.Y, Is.EqualTo(5));
        Assert.That(peca.Rotacao, Is.Zero);
    }
}

public class TestesTabuleiro
{
    // A bomba é usada como peça de uma célula apenas para preparar a grelha.
    // Não representa uma bomba já fixada durante o jogo normal.
    private static void Ocupar(Tabuleiro t, int x, int y)
    {
        t.Fixar(new Peca(TipoPeca.Bomba, x, y));
    }

    private static void PreencherLinha(Tabuleiro t, int y)
    {
        for (int x = 0; x < t.Largura; x++) Ocupar(t, x, y);
    }

    [Test]
    public void Construtor_CriaTabuleiroPadraoVazio()
    {
        var t = new Tabuleiro();

        Assert.That(t.Largura, Is.EqualTo(10));
        Assert.That(t.Altura, Is.EqualTo(20));

        for (int x = 0; x < t.Largura; x++)
            for (int y = 0; y < t.Altura; y++)
                Assert.That(t.EstaOcupada(x, y), Is.False);
    }

    [Test]
    public void Cabe_AceitaPecaDentroDosLimites()
    {
        var t = new Tabuleiro();
        Assert.That(t.Cabe(new Peca(TipoPeca.O, 5, 1), 0, 0, 0), Is.True);
    }

    [TestCase(0, 5, -1, 0)]  // esquerda
    [TestCase(9, 5, 1, 0)]   // direita
    [TestCase(5, 0, 0, -1)]  // topo
    [TestCase(5, 19, 0, 1)]  // fundo
    public void Cabe_RejeitaSaidaDosLimites(int x, int y, int dx, int dy)
    {
        var t = new Tabuleiro();

        Assert.That(t.Cabe(new Peca(TipoPeca.Bomba, x, y), dx, dy, 0), Is.False);
    }

    [Test]
    public void Cabe_RejeitaColisaoComBlocoFixado()
    {
        var t = new Tabuleiro();
        Ocupar(t, 6, 5);
        var peca = new Peca(TipoPeca.Bomba, 5, 5);

        Assert.That(t.Cabe(peca, 0, 0, 0), Is.True);
        Assert.That(t.Cabe(peca, 1, 0, 0), Is.False);
    }

    [Test]
    public void Cabe_RejeitaRotacaoQueSaiDoTabuleiro()
    {
        var t = new Tabuleiro();
        var peca = new Peca(TipoPeca.I, 5, 19);

        Assert.That(t.Cabe(peca, 0, 0, 0), Is.True);
        Assert.That(t.Cabe(peca, 0, 0, 1), Is.False);
    }

    [Test]
    public void Cabe_RejeitaRotacaoContraPecaFixada()
    {
        var t = new Tabuleiro();
        Ocupar(t, 5, 7);
        var peca = new Peca(TipoPeca.I, 5, 5);

        Assert.That(t.Cabe(peca, 0, 0, 0), Is.True);
        Assert.That(t.Cabe(peca, 0, 0, 1), Is.False);
    }

    [Test]
    public void Fixar_GuardaTodosOsBlocosEOTipo()
    {
        var t = new Tabuleiro();
        var peca = new Peca(TipoPeca.O, 3, 10);

        t.Fixar(peca);

        foreach (var b in peca.ObterBlocos(0, 0, 0))
        {
            Assert.That(t.EstaOcupada(b.x, b.y), Is.True);
            Assert.That(t.ObterCelula(b.x, b.y), Is.EqualTo(TipoPeca.O));
        }
        Assert.That(t.ObterCelula(2, 10), Is.Null);
    }

    [Test]
    public void LimparLinhas_NaoApagaLinhaIncompleta()
    {
        var t = new Tabuleiro(4, 6);
        for (int x = 0; x < 3; x++) Ocupar(t, x, 5);

        Assert.That(t.LimparLinhas(), Is.Zero);
        for (int x = 0; x < 3; x++) Assert.That(t.EstaOcupada(x, 5), Is.True);
        Assert.That(t.EstaOcupada(3, 5), Is.False);
    }

    [Test]
    public void LimparLinhas_ApagaUmaLinhaEDesceBlocosAcima()
    {
        var t = new Tabuleiro(4, 6);
        PreencherLinha(t, 5);
        Ocupar(t, 1, 4);

        Assert.That(t.LimparLinhas(), Is.EqualTo(1));
        Assert.That(t.EstaOcupada(1, 5), Is.True);
        Assert.That(t.EstaOcupada(1, 4), Is.False);
        Assert.That(t.EstaOcupada(0, 5), Is.False);
    }

    [Test]
    public void LimparLinhas_ApagaDuasLinhasConsecutivas()
    {
        var t = new Tabuleiro(4, 6);
        PreencherLinha(t, 5);
        PreencherLinha(t, 4);
        Ocupar(t, 2, 3);

        Assert.That(t.LimparLinhas(), Is.EqualTo(2));
        Assert.That(t.EstaOcupada(2, 5), Is.True);
        Assert.That(t.EstaOcupada(2, 4), Is.False);
    }

    [Test]
    public void LimparLinhas_ApagaLinhasSeparadas()
    {
        var t = new Tabuleiro(4, 6);
        PreencherLinha(t, 5);
        PreencherLinha(t, 3);
        Ocupar(t, 3, 2);
        Ocupar(t, 0, 4);

        Assert.That(t.LimparLinhas(), Is.EqualTo(2));
        Assert.That(t.EstaOcupada(0, 5), Is.True);
        Assert.That(t.EstaOcupada(3, 4), Is.True);
    }

    [Test]
    public void LimparLinhas_TambemLimpaLinhaDoTopo()
    {
        var t = new Tabuleiro(4, 6);
        PreencherLinha(t, 0);

        Assert.That(t.LimparLinhas(), Is.EqualTo(1));
        for (int x = 0; x < 4; x++)
            Assert.That(t.EstaOcupada(x, 0), Is.False);
    }

    [Test]
    public void Explodir_RaioDoisApagaApenasAreaCincoPorCinco()
    {
        var t = new Tabuleiro(7, 7);
        for (int x = 1; x <= 5; x++)
            for (int y = 1; y <= 5; y++)
                Ocupar(t, x, y);
        Ocupar(t, 0, 0);
        Ocupar(t, 6, 6);

        Assert.That(t.Explodir(3, 3, 2), Is.EqualTo(25));

        for (int x = 1; x <= 5; x++)
            for (int y = 1; y <= 5; y++)
                Assert.That(t.EstaOcupada(x, y), Is.False);

        Assert.That(t.EstaOcupada(0, 0), Is.True);
        Assert.That(t.EstaOcupada(6, 6), Is.True);
    }

    [Test]
    public void Explodir_NoCantoIgnoraPosicoesForaDaGrelha()
    {
        var t = new Tabuleiro(5, 5);
        Ocupar(t, 0, 0);
        Ocupar(t, 2, 2);
        Ocupar(t, 3, 3);

        Assert.That(t.Explodir(0, 0, 2), Is.EqualTo(2));
        Assert.That(t.EstaOcupada(0, 0), Is.False);
        Assert.That(t.EstaOcupada(2, 2), Is.False);
        Assert.That(t.EstaOcupada(3, 3), Is.True);
    }

    [Test]
    public void Explodir_TabuleiroVazioDevolveZero()
    {
        Assert.That(new Tabuleiro().Explodir(5, 5, 2), Is.Zero);
    }
}

public class TestesPontuacao
{
    [Test]
    public void PontuacaoInicial_ComecaAZerosENivelUm()
    {
        var p = new Pontuacao();

        Assert.That(p.Pontos, Is.Zero);
        Assert.That(p.LinhasLimpas, Is.Zero);
        Assert.That(p.Nivel, Is.EqualTo(1));
        Assert.That(p.Recordes, Is.Empty);
    }

    [TestCase(1, 100)]
    [TestCase(2, 300)]
    [TestCase(3, 500)]
    [TestCase(4, 800)]
    public void AdicionarLinhas_UsaTabelaDePontuacao(int linhas, int pontos)
    {
        var p = new Pontuacao();

        p.AdicionarLinhas(linhas);

        Assert.That(p.Pontos, Is.EqualTo(pontos));
        Assert.That(p.LinhasLimpas, Is.EqualTo(linhas));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(5)]
    public void AdicionarLinhas_IgnoraValoresInvalidos(int linhas)
    {
        var p = new Pontuacao();

        p.AdicionarLinhas(linhas);

        Assert.That(p.Pontos, Is.Zero);
        Assert.That(p.LinhasLimpas, Is.Zero);
    }

    [Test]
    public void Nivel_AumentaAoCompletarDezLinhas()
    {
        var p = new Pontuacao();
        p.AdicionarLinhas(4);
        p.AdicionarLinhas(4);
        p.AdicionarLinhas(1);

        Assert.That(p.Nivel, Is.EqualTo(1));

        p.AdicionarLinhas(1);

        Assert.That(p.LinhasLimpas, Is.EqualTo(10));
        Assert.That(p.Nivel, Is.EqualTo(2));
        Assert.That(p.Pontos, Is.EqualTo(1800));
    }

    [Test]
    public void AdicionarExplosao_DaVintePontosPorBloco()
    {
        var p = new Pontuacao();
        p.AdicionarLinhas(1);
        p.AdicionarExplosao(3);

        Assert.That(p.Pontos, Is.EqualTo(160));
        Assert.That(p.LinhasLimpas, Is.EqualTo(1));
    }

    [Test]
    public void AtualizarRecordes_OrdenaEMantemOsCincoMelhores()
    {
        var p = new Pontuacao();

        // Cada valor representa o número de blocos eliminados noutro jogo.
        foreach (int blocos in new[] { 5, 25, 10, 4, 15, 20 })
        {
            p.Reiniciar();
            p.AdicionarExplosao(blocos);
            p.AtualizarRecordes();
        }

        CollectionAssert.AreEqual(new[] { 500, 400, 300, 200, 100 }, p.Recordes);
    }

    [Test]
    public void Reiniciar_LimpaPontosELinhasMasConservaRecordes()
    {
        var p = new Pontuacao();
        p.AdicionarLinhas(4);
        p.AtualizarRecordes();

        p.Reiniciar();

        Assert.That(p.Pontos, Is.Zero);
        Assert.That(p.LinhasLimpas, Is.Zero);
        Assert.That(p.Nivel, Is.EqualTo(1));
        CollectionAssert.AreEqual(new[] { 800 }, p.Recordes);
    }
}

public class TestesJogo
{
    // Define apenas as peças dos testes, para não depender de Random.
    // A lógica pública de Jogo continua a ser executada normalmente.
    private static void DefinirPropriedade(Jogo jogo, string nome, object valor)
    {
        var propriedade = typeof(Jogo).GetProperty(nome);
        Assert.That(propriedade, Is.Not.Null, "Propriedade não encontrada: " + nome);
        var setter = propriedade.GetSetMethod(true);
        Assert.That(setter, Is.Not.Null, "Setter não encontrado: " + nome);
        setter.Invoke(jogo, new[] { valor });
    }

    private static Jogo CriarJogo(TipoPeca tipo, int x = 5, int y = 1,
                                 TipoPeca proxima = TipoPeca.O)
    {
        var jogo = new Jogo();
        jogo.Iniciar();
        DefinirPropriedade(jogo, nameof(Jogo.PecaAtual), new Peca(tipo, x, y));
        DefinirPropriedade(jogo, nameof(Jogo.ProximoTipo), proxima);
        return jogo;
    }

    private static void Ocupar(Tabuleiro t, int x, int y)
    {
        t.Fixar(new Peca(TipoPeca.Bomba, x, y));
    }

    [Test]
    public void Construtor_ComecaNoMenuSemPeca()
    {
        var jogo = new Jogo();

        Assert.That(jogo.Estado, Is.EqualTo(EstadoJogo.Menu));
        Assert.That(jogo.PecaAtual, Is.Null);
        Assert.That(jogo.Tabuleiro, Is.Not.Null);
    }

    [Test]
    public void Menu_IgnoraControlosEGravidade()
    {
        var jogo = new Jogo();

        jogo.MoverEsquerda();
        jogo.MoverDireita();
        jogo.Rodar();
        jogo.DescerRapido();
        jogo.HardDrop();
        jogo.Pausar();
        jogo.Atualizar(10f);

        Assert.That(jogo.Estado, Is.EqualTo(EstadoJogo.Menu));
        Assert.That(jogo.PecaAtual, Is.Null);
    }

    [Test]
    public void Iniciar_CriaPecaEPassaParaAJogar()
    {
        var jogo = new Jogo();

        jogo.Iniciar();

        Assert.That(jogo.Estado, Is.EqualTo(EstadoJogo.AJogar));
        Assert.That(jogo.PecaAtual, Is.Not.Null);
        Assert.That(jogo.Tabuleiro.Cabe(jogo.PecaAtual, 0, 0, 0), Is.True);
        Assert.That(jogo.PecaAtual.X, Is.EqualTo(jogo.Tabuleiro.Largura / 2));
        Assert.That(jogo.PecaAtual.Y, Is.EqualTo(1));
        Assert.That(Enum.IsDefined(typeof(TipoPeca), jogo.ProximoTipo), Is.True);
    }

    [Test]
    public void Pausar_BloqueiaControlosEGravidade_AteContinuar()
    {
        var jogo = CriarJogo(TipoPeca.T, 5, 5);
        var peca = jogo.PecaAtual;
        int fixadas = 0;
        jogo.PecaFixada += () => fixadas++;

        jogo.Pausar();
        Assert.That(jogo.Estado, Is.EqualTo(EstadoJogo.Pausa));

        jogo.MoverEsquerda();
        jogo.MoverDireita();
        jogo.Rodar();
        jogo.DescerRapido();
        jogo.HardDrop();
        jogo.Atualizar(10f);

        Assert.That(jogo.PecaAtual, Is.SameAs(peca));
        Assert.That(peca.X, Is.EqualTo(5));
        Assert.That(peca.Y, Is.EqualTo(5));
        Assert.That(peca.Rotacao, Is.Zero);
        Assert.That(fixadas, Is.Zero);

        jogo.Pausar();
        Assert.That(jogo.Estado, Is.EqualTo(EstadoJogo.AJogar));

        jogo.DescerRapido();
        Assert.That(peca.Y, Is.EqualTo(6));
    }

    [Test]
    public void MoverEsquerdaEMoverDireita_RespeitamLimites()
    {
        var jogo = CriarJogo(TipoPeca.O);

        for (int i = 0; i < 20; i++) jogo.MoverEsquerda();
        Assert.That(jogo.PecaAtual.X, Is.EqualTo(0));

        for (int i = 0; i < 20; i++) jogo.MoverDireita();
        Assert.That(jogo.PecaAtual.X, Is.EqualTo(8));
    }

    [Test]
    public void MoverDireita_NaoAtravessaBlocoFixado()
    {
        var jogo = CriarJogo(TipoPeca.O, 4, 5);
        Ocupar(jogo.Tabuleiro, 6, 5);

        jogo.MoverDireita();

        Assert.That(jogo.PecaAtual.X, Is.EqualTo(4));
    }

    [Test]
    public void Rodar_RodaQuandoExisteEspaco()
    {
        var jogo = CriarJogo(TipoPeca.I, 5, 5);

        jogo.Rodar();

        Assert.That(jogo.PecaAtual.Rotacao, Is.EqualTo(1));
    }

    [Test]
    public void Rodar_NaoRodaSeForColidirComFundo()
    {
        var jogo = CriarJogo(TipoPeca.I, 5, 19);

        jogo.Rodar();

        Assert.That(jogo.PecaAtual.Rotacao, Is.Zero);
    }

    [Test]
    public void Atualizar_DesceApenasAposIntervalo()
    {
        var jogo = CriarJogo(TipoPeca.T);
        int y = jogo.PecaAtual.Y;

        jogo.Atualizar(jogo.IntervaloTique / 2f);
        Assert.That(jogo.PecaAtual.Y, Is.EqualTo(y));

        jogo.Atualizar(jogo.IntervaloTique / 2f);
        Assert.That(jogo.PecaAtual.Y, Is.EqualTo(y + 1));
    }

    [Test]
    public void DescerRapido_DesceUmaLinhaEReiniciaTemporizador()
    {
        var jogo = CriarJogo(TipoPeca.T);
        int y = jogo.PecaAtual.Y;

        jogo.Atualizar(jogo.IntervaloTique * 0.75f);
        jogo.DescerRapido();

        Assert.That(jogo.PecaAtual.Y, Is.EqualTo(y + 1));

        jogo.Atualizar(jogo.IntervaloTique * 0.5f);
        Assert.That(jogo.PecaAtual.Y, Is.EqualTo(y + 1));

        jogo.Atualizar(jogo.IntervaloTique * 0.5f);
        Assert.That(jogo.PecaAtual.Y, Is.EqualTo(y + 2));
    }

    [Test]
    public void HardDrop_FixaPecaNoFundoEGeraProxima()
    {
        var jogo = CriarJogo(TipoPeca.O, 4, 1, TipoPeca.T);
        var anterior = jogo.PecaAtual;
        int fixadas = 0;
        jogo.PecaFixada += () => fixadas++;

        jogo.HardDrop();

        foreach (int x in new[] { 4, 5 })
            foreach (int y in new[] { 18, 19 })
                Assert.That(jogo.Tabuleiro.ObterCelula(x, y), Is.EqualTo(TipoPeca.O));

        Assert.That(fixadas, Is.EqualTo(1));
        Assert.That(jogo.PecaAtual, Is.Not.SameAs(anterior));
        Assert.That(jogo.PecaAtual.Tipo, Is.EqualTo(TipoPeca.T));
        Assert.That(jogo.PecaAtual.Y, Is.EqualTo(1));
    }

    [Test]
    public void HardDrop_ParaEmCimaDeBlocosFixados()
    {
        var jogo = CriarJogo(TipoPeca.O, 4, 1);
        Ocupar(jogo.Tabuleiro, 4, 15);

        jogo.HardDrop();

        Assert.That(jogo.Tabuleiro.ObterCelula(4, 14), Is.EqualTo(TipoPeca.O));
        Assert.That(jogo.Tabuleiro.ObterCelula(5, 14), Is.EqualTo(TipoPeca.O));
        Assert.That(jogo.Tabuleiro.ObterCelula(4, 15), Is.EqualTo(TipoPeca.Bomba));
    }

    [Test]
    public void FixarPeca_CompletaUmaLinhaEEmiteEvento()
    {
        var jogo = CriarJogo(TipoPeca.I, 1, 18);
        for (int x = 4; x < 10; x++) Ocupar(jogo.Tabuleiro, x, 19);
        var eventos = new List<int>();
        jogo.LinhasLimpas += eventos.Add;

        jogo.HardDrop();

        Assert.That(jogo.Pontuacao.Pontos, Is.EqualTo(100));
        Assert.That(jogo.Pontuacao.LinhasLimpas, Is.EqualTo(1));
        CollectionAssert.AreEqual(new[] { 1 }, eventos);
        for (int x = 0; x < 10; x++)
            Assert.That(jogo.Tabuleiro.EstaOcupada(x, 19), Is.False);
    }

    [Test]
    public void FixarPeca_CompletaDuasLinhasEEmiteEventoComDois()
    {
        var jogo = CriarJogo(TipoPeca.O, 0, 17);
        for (int x = 2; x < 10; x++)
        {
            Ocupar(jogo.Tabuleiro, x, 18);
            Ocupar(jogo.Tabuleiro, x, 19);
        }
        var eventos = new List<int>();
        jogo.LinhasLimpas += eventos.Add;

        jogo.HardDrop();

        Assert.That(jogo.Pontuacao.Pontos, Is.EqualTo(300));
        Assert.That(jogo.Pontuacao.LinhasLimpas, Is.EqualTo(2));
        CollectionAssert.AreEqual(new[] { 2 }, eventos);
    }

    [Test]
    public void FixarPeca_SemLinhaCompletaNaoEmiteEventoDeLinhas()
    {
        var jogo = CriarJogo(TipoPeca.O);
        int eventos = 0;
        jogo.LinhasLimpas += _ => eventos++;

        jogo.HardDrop();

        Assert.That(eventos, Is.Zero);
        Assert.That(jogo.Pontuacao.Pontos, Is.Zero);
    }

    [Test]
    public void Bomba_ExplodeDaPontosEEmiteEventoSemFixar()
    {
        var jogo = CriarJogo(TipoPeca.Bomba, 5, 17, TipoPeca.T);
        Ocupar(jogo.Tabuleiro, 5, 18); // impede a bomba de descer
        Ocupar(jogo.Tabuleiro, 3, 17);
        Ocupar(jogo.Tabuleiro, 7, 19);
        Ocupar(jogo.Tabuleiro, 8, 17); // fora do raio

        var explosoes = new List<int>();
        int fixadas = 0;
        int eventosLinhas = 0;
        jogo.BombaExplodiu += explosoes.Add;
        jogo.PecaFixada += () => fixadas++;
        jogo.LinhasLimpas += _ => eventosLinhas++;

        jogo.HardDrop();

        CollectionAssert.AreEqual(new[] { 3 }, explosoes);
        Assert.That(jogo.Pontuacao.Pontos, Is.EqualTo(60));
        Assert.That(jogo.Pontuacao.LinhasLimpas, Is.Zero);
        Assert.That(fixadas, Is.Zero);
        Assert.That(eventosLinhas, Is.Zero);
        Assert.That(jogo.Tabuleiro.EstaOcupada(5, 18), Is.False);
        Assert.That(jogo.Tabuleiro.EstaOcupada(3, 17), Is.False);
        Assert.That(jogo.Tabuleiro.EstaOcupada(7, 19), Is.False);
        Assert.That(jogo.Tabuleiro.EstaOcupada(5, 17), Is.False);
        Assert.That(jogo.Tabuleiro.EstaOcupada(8, 17), Is.True);
        Assert.That(jogo.PecaAtual.Tipo, Is.EqualTo(TipoPeca.T));
    }

    private static Jogo CriarJogoPrestesATerminar()
    {
        var jogo = CriarJogo(TipoPeca.I, 1, 19, TipoPeca.O);
        // Bloqueia a posição de nascimento da próxima peça O.
        Ocupar(jogo.Tabuleiro, jogo.Tabuleiro.Largura / 2, 1);
        jogo.Pontuacao.AdicionarLinhas(2);
        return jogo;
    }

    [Test]
    public void GameOver_QuandoProximaPecaNaoCabe()
    {
        var jogo = CriarJogoPrestesATerminar();
        int eventos = 0;
        jogo.JogoTerminado += () => eventos++;

        jogo.HardDrop();

        Assert.That(jogo.Estado, Is.EqualTo(EstadoJogo.Terminado));
        Assert.That(eventos, Is.EqualTo(1));
        CollectionAssert.AreEqual(new[] { 300 }, jogo.Pontuacao.Recordes);

        // Os comandos são ignorados após o fim do jogo.
        var peca = jogo.PecaAtual;
        jogo.HardDrop();
        jogo.Pausar();
        jogo.Atualizar(10f);

        Assert.That(jogo.Estado, Is.EqualTo(EstadoJogo.Terminado));
        Assert.That(jogo.PecaAtual, Is.SameAs(peca));
        Assert.That(eventos, Is.EqualTo(1));
    }

    [Test]
    public void Iniciar_DepoisDePerder_ReiniciaGrelhaEPontosMasMantemRecordes()
    {
        var jogo = CriarJogoPrestesATerminar();
        jogo.HardDrop();

        jogo.Iniciar();

        Assert.That(jogo.Estado, Is.EqualTo(EstadoJogo.AJogar));
        Assert.That(jogo.Pontuacao.Pontos, Is.Zero);
        Assert.That(jogo.Pontuacao.LinhasLimpas, Is.Zero);
        Assert.That(jogo.Pontuacao.Nivel, Is.EqualTo(1));
        CollectionAssert.AreEqual(new[] { 300 }, jogo.Pontuacao.Recordes);

        for (int x = 0; x < jogo.Tabuleiro.Largura; x++)
            for (int y = 0; y < jogo.Tabuleiro.Altura; y++)
                Assert.That(jogo.Tabuleiro.EstaOcupada(x, y), Is.False);
    }

    [Test]
    public void IntervaloTique_DiminuiComNivelERespeitaMinimo()
    {
        var jogo = new Jogo();

        Assert.That(jogo.IntervaloTique, Is.EqualTo(1f).Within(0.0001f));

        jogo.Pontuacao.AdicionarLinhas(4);
        jogo.Pontuacao.AdicionarLinhas(4);
        jogo.Pontuacao.AdicionarLinhas(2);

        Assert.That(jogo.Pontuacao.Nivel, Is.EqualTo(2));
        Assert.That(jogo.IntervaloTique, Is.EqualTo(0.9f).Within(0.0001f));

        // Avança muitos níveis para confirmar o limite de velocidade.
        for (int i = 0; i < 30; i++) jogo.Pontuacao.AdicionarLinhas(4);

        Assert.That(jogo.IntervaloTique, Is.EqualTo(0.1f).Within(0.0001f));
    }
}
