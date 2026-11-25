using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ControladorJogo : MonoBehaviour
{
    // Ligar no Inspector.
    public GameObject prefabBloco;
    public TMP_Text textoInfo;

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
    };

    void Start()
    {
        jogo = new Jogo();
        jogo.Iniciar();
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

        if (jogo.Estado == EstadoJogo.Terminado && Input.GetKeyDown(KeyCode.Return))
            jogo.Iniciar();

        // Gravidade
        jogo.Atualizar(Time.deltaTime);

        // Mostrar no ecrã
        Desenhar();
    }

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
                bloco.transform.localScale = Vector3.one * 0.95f;
                celulas[x, y] = bloco.GetComponent<SpriteRenderer>();
            }
        }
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
                celulas[x, y].color = tipo.HasValue ? cores[tipo.Value] : corVazia;
            }
        }

        // 2. Peça a cair, por cima
        Color corPeca = cores[jogo.PecaAtual.Tipo];
        foreach (var bloco in jogo.PecaAtual.ObterBlocos(0, 0, 0))
        {
            if (bloco.y >= 0 && bloco.y < tabuleiro.Altura)
                celulas[bloco.x, bloco.y].color = corPeca;
        }

        AtualizarTexto();
    }

    private void AtualizarTexto()
    {
        Pontuacao p = jogo.Pontuacao;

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