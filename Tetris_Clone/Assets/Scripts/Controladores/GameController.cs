using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ControladorJogo : MonoBehaviour
{
    // Ligar no Inspector.
    public GameObject prefabBloco;
    public TMP_Text textoInfo;

    // Arrasta a imagem da bomba para aqui, no Inspector.
    public Sprite spriteBomba;

    // Fontes de som (uma para a música, outra para os efeitos).
    public AudioSource musica;
    public AudioSource efeitos;

    // SFX
    public AudioClip somPousar;
    public AudioClip somLinha;
    public AudioClip somDuasLinhas;
    public AudioClip somExplosao;
    public AudioClip somGameOver;

    // O sprite normal do quadrado, guardado no início.
    private Sprite spriteBloco;

    private Jogo jogo;

    // Um quadrado por célula da grelha.
    private SpriteRenderer[,] celulas;

    private Color corVazia = new Color(0.15f, 0.15f, 0.15f);

    private Dictionary<TipoPeca, Color> cores = new Dictionary<TipoPeca, Color>
    {
        { TipoPeca.I, Color.cyan },
        { TipoPeca.O, Color.yellow },
        { TipoPeca.T, new Color(0.6f, 0f, 0.8f) },  // roxo
        { TipoPeca.S, Color.green },
        { TipoPeca.Z, Color.red },
        { TipoPeca.J, Color.blue },
        { TipoPeca.L, new Color(1f, 0.5f, 0f) },    // laranja
        { TipoPeca.Bomba, Color.white },
    };

    void Start()
    {
        jogo = new Jogo();   // o jogo começa no estado Menu

        jogo.PecaFixada += TocarPousar;
        jogo.LinhasLimpas += TocarLinhas;
        jogo.BombaExplodiu += TocarExplosao;
        jogo.JogoTerminado += TocarGameOver;

        CriarCelulas();
    }

    void Update()
    {
        // Input: uma ação por cada toque
        if (Input.GetKeyDown(KeyCode.LeftArrow)) jogo.MoverEsquerda();
        if (Input.GetKeyDown(KeyCode.RightArrow)) jogo.MoverDireita();
        if (Input.GetKeyDown(KeyCode.UpArrow)) jogo.Rodar();
        if (Input.GetKeyDown(KeyCode.DownArrow)) jogo.DescerRapido();
        if (Input.GetKeyDown(KeyCode.Space)) jogo.HardDrop();
        if (Input.GetKeyDown(KeyCode.P)) jogo.Pausar();

        // MUDOU: o Enter começa o jogo no Menu e recomeça-o depois de perder.
        bool podeComecar = jogo.Estado == EstadoJogo.Menu || jogo.Estado == EstadoJogo.Terminado;
        if (podeComecar && Input.GetKeyDown(KeyCode.Return))
        {
            jogo.Iniciar();
            musica.Play(); // a música volta ao início
        }

        // Gravidade
        jogo.Atualizar(Time.deltaTime);

        // Mostrar no ecrã
        Desenhar();
    }

    // ---- Sons ----

    private void TocarPousar()
    {
        efeitos.PlayOneShot(somPousar);
    }

    private void TocarLinhas(int n)
    {
        // 2 ou mais linhas têm um som especial.
        if (n >= 2) efeitos.PlayOneShot(somDuasLinhas);
        else efeitos.PlayOneShot(somLinha);
    }

    private void TocarExplosao(int apagados)
    {
        efeitos.PlayOneShot(somExplosao);
    }

    private void TocarGameOver()
    {
        musica.Stop();                      // corta a música de fundo
        efeitos.PlayOneShot(somGameOver);   // toca o som de game over
    }

    // ---- Desenho ----

    // Cria os quadrados uma vez só.
    private void CriarCelulas()
    {
        int largura = jogo.Tabuleiro.Largura;
        int altura = jogo.Tabuleiro.Altura;
        celulas = new SpriteRenderer[largura, altura];

        for (int x = 0; x < largura; x++)
        {
            for (int y = 0; y < altura; y++)
            {
                // A linha 0 da grelha é a de cima; no Unity o Y cresce para cima.
                Vector3 posicao = new Vector3(x, altura - 1 - y, 0);

                GameObject bloco = Instantiate(prefabBloco, posicao, Quaternion.identity, transform);
                bloco.transform.localScale = Vector3.one * 0.9f;
                celulas[x, y] = bloco.GetComponent<SpriteRenderer>();
            }
        }
        spriteBloco = celulas[0, 0].sprite;
    }

    // A cada frame: pinta cada quadrado conforme o estado do jogo.
    private void Desenhar()
    {
        Tabuleiro tabuleiro = jogo.Tabuleiro;

        // 1. Blocos fixados
        for (int x = 0; x < tabuleiro.Largura; x++)
        {
            for (int y = 0; y < tabuleiro.Altura; y++)
            {
                TipoPeca? tipo = tabuleiro.ObterCelula(x, y);
                celulas[x, y].sprite = spriteBloco;
                celulas[x, y].color = tipo.HasValue ? cores[tipo.Value] : corVazia;
            }
        }

        AtualizarTexto();

        // MUDOU: no Menu ainda não há peça, por isso não há mais nada a desenhar.
        if (jogo.PecaAtual == null) return;

        // 2. Peça a cair: a bomba usa a sua própria imagem.
        bool eBomba = jogo.PecaAtual.Tipo == TipoPeca.Bomba;
        foreach (var bloco in jogo.PecaAtual.ObterBlocos(0, 0, 0))
        {
            if (bloco.y < 0 || bloco.y >= tabuleiro.Altura) continue;

            celulas[bloco.x, bloco.y].sprite = eBomba ? spriteBomba : spriteBloco;
            celulas[bloco.x, bloco.y].color = eBomba ? Color.white : cores[jogo.PecaAtual.Tipo];
        }
    }

    private void AtualizarTexto()
    {
        Pontuacao p = jogo.Pontuacao;

        // MUDOU: ecrã próprio para o Menu.
        if (jogo.Estado == EstadoJogo.Menu)
        {
            textoInfo.text = "TETRIS\n\nCarrega Enter\npara começar";
            return;
        }

        string texto =
            $"Pontos: {p.Pontos}\n" +
            $"Linhas: {p.LinhasLimpas}\n" +
            $"Nível: {p.Nivel}\n" +
            $"Próxima: {jogo.ProximoTipo}\n";

        if (jogo.Estado == EstadoJogo.Pausa)
        {
            texto += "\nPAUSA\n(P para continuar)";
        }
        else if (jogo.Estado == EstadoJogo.Terminado)
        {
            texto += "\nFIM DO JOGO\n(Enter para recomeçar)\n\nRecordes:\n";
            for (int i = 0; i < p.Recordes.Count; i++)
            {
                texto += $"{i + 1}. {p.Recordes[i]}\n";
            }
        }

        textoInfo.text = texto;
    }
}