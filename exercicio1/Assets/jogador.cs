using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class jogador : MonoBehaviour
{
    public Rigidbody corpoJogador;
    public TMP_Text vidas;
    public TMP_Text pontos;
    public TMP_Text moedas;

    [Header("Áudio (carregado de Assets/Resources/Audio)")]
    [SerializeField] private string musicaPath = "Audio/musica";
    [SerializeField] private string moedaPath = "Audio/moeda";
    [SerializeField] private string danoPath = "Audio/dano";

    private float movimentoLateral;
    private GameObject[] gruposMoedas;
    private Vector3 posicaoInicialJogador;
    private Quaternion rotacaoInicialJogador;
    private int vidasIniciais = 5;
    private int vidasRestantes = 5;
    private int moedasApanhadas;
    private bool fimAgendado;
    private AudioSource musicaSource;
    private AudioSource efeitosSource;
    private AudioClip somMoeda;
    private AudioClip somDano;
    private Canvas menuCanvas;
    private GameObject painelInformativo;
    private bool nivelTerminado;

    [Header("Velocidade do jogo")]
    [SerializeField] private float velocidadeLateral = 6f;
    [SerializeField] private float velocidadeFrente = 7f;
    [SerializeField] private float velocidadeLateralNivel2 = 9f;
    [SerializeField] private float velocidadeFrenteNivel2 = 12f;

    [Header("Moedas no percurso")]
    [Min(1)] [SerializeField] private int moedasPorPercurso = 20;
    [Min(0f)] [SerializeField] private float distanciaLateralMoedas = 1.35f;

    private const float velocidadeRotacaoMoedas = 120f;
    private const float limiteQueda = -5f;
    private float fimDoPercurso = 25f;

    private void Awake()
    {
        if (corpoJogador == null)
            return;

        corpoJogador.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        corpoJogador.interpolation = RigidbodyInterpolation.Interpolate;
        corpoJogador.constraints |= RigidbodyConstraints.FreezeRotation;
    }

    private void Start()
    {
        if (corpoJogador != null)
        {
            posicaoInicialJogador = corpoJogador.position;
            rotacaoInicialJogador = corpoJogador.rotation;
        }

        if (vidas != null)
        {
            string textoVidas = vidas.text.Replace("<color=#FF4D6D>♥</color>", "").Trim();
            if (int.TryParse(textoVidas, out int totalVidas))
                vidasIniciais = totalVidas;
        }
        vidasRestantes = vidasIniciais;
        CriarIconeVidaHUD();
        AtualizarContadorVidas();

        moedasApanhadas = 0;
        ConfigurarDificuldadeDoNivel();
        ConfigurarMoedasDoNivel();
        CriarIconeMoedaHUD();
        AtualizarContadorMoedas();
        PrepararAudio();
        AplicarVariacaoNivel();
        CalcularFimDoPercurso();
        PrepararMoedas();
        CriarMenuInicial();
    }

    private void ConfigurarDificuldadeDoNivel()
    {
        // O nível 2 aumenta o ritmo sem alterar a velocidade inicial do nível 1.
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            velocidadeFrente = velocidadeFrenteNivel2;
            velocidadeLateral = velocidadeLateralNivel2;
        }
    }

    private void ConfigurarMoedasDoNivel()
    {
        // O nível 1 recebe mais 15 moedas; o nível 2 mantém a quantidade anterior.
        if (SceneManager.GetActiveScene().buildIndex == 0)
            moedasPorPercurso = 35;
    }

    private void AplicarVariacaoNivel()
    {
        // O segundo nível reutiliza o percurso com posições de obstáculos e
        // moedas ligeiramente alteradas para criar um desafio diferente.
        if (SceneManager.GetActiveScene().buildIndex != 1)
            return;

        GameObject[] obstaculos = GameObject.FindGameObjectsWithTag("bad");
        for (int i = 0; i < obstaculos.Length; i++)
        {
            Vector3 p = obstaculos[i].transform.position;
            // As demonstrações da aula ficam numa zona lateral separada.
            if (Mathf.Abs(p.x) > 10f)
                continue;
            p.x += (i % 2 == 0 ? 0.65f : -0.65f);
            obstaculos[i].transform.position = p;
        }

        if (gruposMoedas == null)
            return;

        foreach (GameObject grupo in gruposMoedas)
        {
            if (grupo == null)
                continue;
            Vector3 p = grupo.transform.position;
            p.x = -p.x;
            grupo.transform.position = p;
        }
    }

    private void CriarMenuInicial()
    {
        Time.timeScale = 0f;
        menuCanvas = new GameObject("Menu de Jogo").AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvas.sortingOrder = 100;
        CanvasScaler scaler = menuCanvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        menuCanvas.gameObject.AddComponent<GraphicRaycaster>();

        GameObject fundo = new GameObject("Painel Menu", typeof(RectTransform), typeof(Image));
        fundo.transform.SetParent(menuCanvas.transform, false);
        RectTransform fundoRect = fundo.GetComponent<RectTransform>();
        fundoRect.anchorMin = Vector2.zero;
        fundoRect.anchorMax = Vector2.one;
        fundoRect.offsetMin = Vector2.zero;
        fundoRect.offsetMax = Vector2.zero;
        fundo.GetComponent<Image>().color = new Color(0.035f, 0.055f, 0.09f, 0.08f);

        GameObject cartao = new GameObject("Painel Principal", typeof(RectTransform), typeof(Image));
        cartao.transform.SetParent(fundo.transform, false);
        RectTransform cartaoRect = cartao.GetComponent<RectTransform>();
        cartaoRect.anchorMin = cartaoRect.anchorMax = new Vector2(0.5f, 0.5f);
        cartaoRect.anchoredPosition = Vector2.zero;
        cartaoRect.sizeDelta = new Vector2(900, 600);
        cartao.GetComponent<Image>().color = new Color(0.035f, 0.055f, 0.09f, 0.58f);

        CriarTexto(cartao.transform, "EXERCÍCIO 1", 64, new Vector2(0, 180), new Vector2(800, 100));
        int nivel = SceneManager.GetActiveScene().buildIndex + 1;
        CriarTexto(cartao.transform, "NÍVEL " + nivel, 32, new Vector2(0, 105), new Vector2(600, 60));
        CriarBotao(cartao.transform, "Começar", new Vector2(0, 35), IniciarJogo);
        CriarBotao(cartao.transform, "Como jogar", new Vector2(0, -50), MostrarInstrucoes);
        CriarBotao(cartao.transform, "Sair", new Vector2(0, -135), SairDoJogo);
        CriarPainelInformativo(cartao.transform);
    }

    private void CriarPainelInformativo(Transform pai)
    {
        painelInformativo = new GameObject("Painel Informativo", typeof(RectTransform), typeof(Image));
        painelInformativo.transform.SetParent(pai, false);
        RectTransform rect = painelInformativo.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0, -10);
        rect.sizeDelta = new Vector2(860, 520);
        painelInformativo.GetComponent<Image>().color = new Color(0.04f, 0.08f, 0.13f, 1f);
        CriarTexto(painelInformativo.transform, "COMO JOGAR", 48, new Vector2(0, 170), new Vector2(800, 70));
        CriarTexto(painelInformativo.transform,
            "Setas ou A/D: mover para os lados\nDesvia das barreiras para não perder vidas.\nApanha as moedas pelo percurso.",
            30, new Vector2(0, 40), new Vector2(800, 220));
        CriarBotao(painelInformativo.transform, "Voltar", new Vector2(0, -175), EsconderInstrucoes);
        painelInformativo.SetActive(false);
    }

    private void MostrarInstrucoes()
    {
        if (painelInformativo != null)
            painelInformativo.SetActive(true);
    }

    private void EsconderInstrucoes()
    {
        if (painelInformativo != null)
            painelInformativo.SetActive(false);
    }

    private TMP_Text CriarTexto(Transform pai, string conteudo, int tamanho, Vector2 posicao, Vector2 dimensao)
    {
        GameObject obj = new GameObject("Texto " + conteudo, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(pai, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicao;
        rect.sizeDelta = dimensao;
        TMP_Text texto = obj.GetComponent<TMP_Text>();
        texto.text = conteudo;
        if (moedas != null)
            texto.font = moedas.font;
        texto.fontSize = tamanho;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = Color.white;
        return texto;
    }

    private void CriarBotao(Transform pai, string rotulo, Vector2 posicao, UnityEngine.Events.UnityAction acao)
    {
        GameObject obj = new GameObject("Botão " + rotulo, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(pai, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicao;
        rect.sizeDelta = new Vector2(360, 68);
        obj.GetComponent<Image>().color = new Color(1f, 0.76f, 0.08f, 1f);
        obj.GetComponent<Button>().onClick.AddListener(acao);
        CriarTexto(obj.transform, rotulo, 30, Vector2.zero, rect.sizeDelta);
    }

    private void IniciarJogo()
    {
        Time.timeScale = 1f;
        if (menuCanvas != null)
            Destroy(menuCanvas.gameObject);
    }

    private void SairDoJogo()
    {
        Application.Quit();
    }

    private void PrepararMoedas()
    {
        gruposMoedas = GameObject.FindGameObjectsWithTag("bom");

        if (gruposMoedas.Length > 0)
            EspalharMoedasPeloPercurso(gruposMoedas[0]);

        // Os modelos importados não têm colliders. Cada moeda recebe o seu
        // próprio trigger para não recolher o grupo inteiro de uma vez.
        foreach (GameObject grupo in gruposMoedas)
        {
            foreach (Transform moeda in grupo.transform)
            {
                SphereCollider trigger = moeda.GetComponent<SphereCollider>();
                if (trigger == null)
                    trigger = moeda.gameObject.AddComponent<SphereCollider>();

                trigger.isTrigger = true;
                Renderer[] renderers = moeda.GetComponentsInChildren<Renderer>();
                if (renderers.Length == 0)
                    continue;

                Bounds limites = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                    limites.Encapsulate(renderers[i].bounds);

                trigger.center = moeda.InverseTransformPoint(limites.center);
                trigger.radius = Mathf.Max(limites.extents.x, limites.extents.y, limites.extents.z);
            }
        }
    }

    private void EspalharMoedasPeloPercurso(GameObject modelo)
    {
        if (modelo.transform.childCount == 0 || moedasPorPercurso <= 0)
            return;

        Transform moedaModelo = modelo.transform.GetChild(0);
        Vector3 posicaoInicial = moedaModelo.position;
        Quaternion rotacaoInicial = moedaModelo.rotation;
        GameObject[] moedasAntigas = new GameObject[modelo.transform.childCount];
        for (int i = 0; i < moedasAntigas.Length; i++)
            moedasAntigas[i] = modelo.transform.GetChild(i).gameObject;

        float inicio = Mathf.Max(posicaoInicial.z, corpoJogador.position.z + 8f);
        float fim = Mathf.Max(inicio, fimDoPercurso - 5f);
        float[] faixas = { 0f, -distanciaLateralMoedas, 0f, distanciaLateralMoedas };

        for (int i = 0; i < moedasPorPercurso; i++)
        {
            GameObject moeda = Instantiate(moedaModelo.gameObject, modelo.transform);
            moeda.name = "Moeda " + (i + 1);
            float progresso = moedasPorPercurso == 1 ? 0f : i / (float)(moedasPorPercurso - 1);
            float z = Mathf.Lerp(inicio, fim, progresso);
            float x = posicaoInicial.x + faixas[i % faixas.Length];
            moeda.transform.SetPositionAndRotation(
                new Vector3(x, posicaoInicial.y, z), rotacaoInicial);
        }

        foreach (GameObject moedaAntiga in moedasAntigas)
            Destroy(moedaAntiga);

        gruposMoedas = new[] { modelo };
    }

    private void PrepararAudio()
    {
        AudioClip musica = Resources.Load<AudioClip>(musicaPath);
        somMoeda = Resources.Load<AudioClip>(moedaPath);
        somDano = Resources.Load<AudioClip>(danoPath);

        musicaSource = gameObject.AddComponent<AudioSource>();
        musicaSource.playOnAwake = false;
        musicaSource.loop = true;
        musicaSource.volume = 0.22f;
        musicaSource.spatialBlend = 0f;

        efeitosSource = gameObject.AddComponent<AudioSource>();
        efeitosSource.playOnAwake = false;
        efeitosSource.loop = false;
        efeitosSource.volume = 0.75f;
        efeitosSource.spatialBlend = 0f;

        if (musica != null)
        {
            musicaSource.clip = musica;
            musicaSource.Play();
        }
        else
        {
            Debug.LogWarning("Não foi encontrada a música em Assets/Resources/" + musicaPath + ".wav");
        }
    }

    private void Update()
    {
        if (!fimAgendado && !nivelTerminado && corpoJogador != null && corpoJogador.position.z >= fimDoPercurso + 5f)
        {
            MostrarFimDeNivel();
            return;
        }

        if (corpoJogador != null && !fimAgendado && corpoJogador.position.y < limiteQueda)
        {
            ReiniciarNivel();
            return;
        }

        if (fimAgendado)
            return;

        if (gruposMoedas != null)
        {
            foreach (GameObject grupo in gruposMoedas)
            {
                if (grupo == null)
                    continue;

                foreach (Transform modeloMoeda in grupo.transform)
                    modeloMoeda.Rotate(0f, velocidadeRotacaoMoedas * Time.deltaTime, 0f, Space.Self);
            }
        }

        Keyboard teclado = Keyboard.current;
        movimentoLateral = 0f;
        if (teclado == null)
            return;

        if (teclado.leftArrowKey.isPressed || teclado.aKey.isPressed)
            movimentoLateral -= 1f;
        if (teclado.rightArrowKey.isPressed || teclado.dKey.isPressed)
            movimentoLateral += 1f;
    }

    private void CalcularFimDoPercurso()
    {
        fimDoPercurso = 25f;
        foreach (GameObject obstaculo in GameObject.FindGameObjectsWithTag("bad"))
        {
            // Ignora o obstáculo da demonstração, que está fora da pista.
            if (Mathf.Abs(obstaculo.transform.position.x) > 10f)
                continue;

            Collider col = obstaculo.GetComponentInChildren<Collider>();
            if (col != null)
                fimDoPercurso = Mathf.Max(fimDoPercurso, col.bounds.max.z);
            else
                fimDoPercurso = Mathf.Max(fimDoPercurso, obstaculo.transform.position.z);
        }
    }

    private void MostrarFimDeNivel()
    {
        nivelTerminado = true;
        Time.timeScale = 0f;
        if (menuCanvas != null)
            Destroy(menuCanvas.gameObject);

        menuCanvas = new GameObject("Fim do Nível").AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvas.sortingOrder = 100;
        CanvasScaler scaler = menuCanvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        menuCanvas.gameObject.AddComponent<GraphicRaycaster>();

        GameObject fundo = new GameObject("Painel Fim", typeof(RectTransform), typeof(Image));
        fundo.transform.SetParent(menuCanvas.transform, false);
        RectTransform rect = fundo.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        fundo.GetComponent<Image>().color = new Color(0.035f, 0.055f, 0.09f, 0.9f);
        CriarTexto(fundo.transform, "NÍVEL CONCLUÍDO", 56, new Vector2(0, 130), new Vector2(1000, 90));

        if (SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings)
            CriarBotao(fundo.transform, "Próximo nível", new Vector2(0, 15), CarregarProximoNivel);
        else
            CriarBotao(fundo.transform, "Menu inicial", new Vector2(0, 15), VoltarAoMenu);

        CriarBotao(fundo.transform, "Sair", new Vector2(0, -80), SairDoJogo);
    }

    private void CarregarProximoNivel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void VoltarAoMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    private void FixedUpdate()
    {
        if (corpoJogador == null || fimAgendado)
            return;

        Vector3 velocidade = corpoJogador.linearVelocity;
        velocidade.x = movimentoLateral * velocidadeLateral;
        velocidade.z = velocidadeFrente;
        corpoJogador.linearVelocity = velocidade;
    }

    public void TratarColisao(Collision colisao)
    {
        if (fimAgendado || !colisao.gameObject.CompareTag("bad"))
            return;

        if (corpoJogador != null)
        {
            corpoJogador.angularVelocity = Vector3.zero;
            corpoJogador.rotation = rotacaoInicialJogador;
        }

        if (somDano != null && efeitosSource != null)
            efeitosSource.PlayOneShot(somDano);

        if (vidas != null)
        {
            vidasRestantes = Mathf.Max(0, vidasRestantes - 1);
            AtualizarContadorVidas();
            if (vidasRestantes == 0)
                ReiniciarNivel();
        }
    }

    public void TratarTrigger(Collider objeto)
    {
        if (fimAgendado)
            return;

        // A etiqueta "bom" está no agrupador; sobe-se a hierarquia até à moeda.
        Transform moeda = objeto.transform;
        while (moeda.parent != null && !moeda.parent.CompareTag("bom"))
            moeda = moeda.parent;

        if (moeda.parent == null || !moeda.parent.CompareTag("bom"))
            return;

        moedasApanhadas++;
        AtualizarContadorMoedas();
        if (somMoeda != null && efeitosSource != null)
            efeitosSource.PlayOneShot(somMoeda);
        Destroy(moeda.gameObject);
    }

    private void AtualizarContadorMoedas()
    {
        if (moedas != null)
            moedas.text = "Moedas: " + moedasApanhadas;
    }

    private void CriarIconeMoedaHUD()
    {
        if (moedas == null)
            return;

        Texture2D textura = Resources.Load<Texture2D>("HUD/moeda");
        if (textura == null)
        {
            Debug.LogWarning("Não foi encontrada a imagem da moeda em Assets/Resources/HUD/moeda.png");
            return;
        }

        RectTransform textoRect = moedas.rectTransform;
        Vector2 posicaoOriginal = textoRect.anchoredPosition;
        textoRect.anchoredPosition += new Vector2(24f, 0f);
        CriarImagemHud("Ícone de Moeda", textura, textoRect.parent,
            textoRect.anchorMin, posicaoOriginal + new Vector2(-144f, 24f), 34f);
    }

    private void CriarIconeVidaHUD()
    {
        if (vidas == null)
            return;

        Texture2D textura = Resources.Load<Texture2D>("HUD/coracao");
        if (textura == null)
        {
            Debug.LogWarning("Não foi encontrada a imagem do coração em Assets/Resources/HUD/coracao.png");
            return;
        }

        RectTransform textoRect = vidas.rectTransform;
        Vector2 posicaoOriginal = textoRect.anchoredPosition;
        textoRect.anchoredPosition += new Vector2(38f, 0f);
        CriarImagemHud("Ícone de Vida", textura, textoRect.parent,
            textoRect.anchorMin, posicaoOriginal + new Vector2(15f, 0f), 34f);
    }

    private void CriarImagemHud(string nome, Texture2D textura, Transform pai,
        Vector2 ancora, Vector2 posicao, float tamanho)
    {
        GameObject icone = new GameObject(nome, typeof(RectTransform), typeof(RawImage));
        icone.transform.SetParent(pai, false);
        RectTransform iconeRect = icone.GetComponent<RectTransform>();
        iconeRect.anchorMin = iconeRect.anchorMax = ancora;
        iconeRect.anchoredPosition = posicao;
        iconeRect.sizeDelta = new Vector2(tamanho, tamanho);
        RawImage imagem = icone.GetComponent<RawImage>();
        imagem.texture = textura;
        imagem.raycastTarget = false;
    }

    private void AtualizarContadorVidas()
    {
        if (vidas != null)
            vidas.text = vidasRestantes.ToString();
    }

    private void ReiniciarNivel()
    {
        if (fimAgendado)
            return;

        fimAgendado = true;
        if (menuCanvas != null)
            Destroy(menuCanvas.gameObject);
        movimentoLateral = 0f;
        if (corpoJogador != null)
            corpoJogador.linearVelocity = Vector3.zero;

        MostrarDerrota();
    }

    private void MostrarDerrota()
    {
        Time.timeScale = 0f;
        menuCanvas = new GameObject("Menu de Derrota").AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvas.sortingOrder = 100;
        CanvasScaler scaler = menuCanvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        menuCanvas.gameObject.AddComponent<GraphicRaycaster>();

        GameObject fundo = new GameObject("Painel Derrota", typeof(RectTransform), typeof(Image));
        fundo.transform.SetParent(menuCanvas.transform, false);
        RectTransform rect = fundo.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        fundo.GetComponent<Image>().color = new Color(0.035f, 0.025f, 0.04f, 0.9f);
        CriarTexto(fundo.transform, "PERDESTE", 60, new Vector2(0, 130), new Vector2(800, 100));
        CriarBotao(fundo.transform, "Voltar ao menu", new Vector2(0, 15), VoltarAoMenu);
        CriarBotao(fundo.transform, "Tentar novamente", new Vector2(0, -80), TentarNovamente);
        CriarBotao(fundo.transform, "Sair", new Vector2(0, -175), SairDoJogo);
    }

    private void TentarNovamente()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
