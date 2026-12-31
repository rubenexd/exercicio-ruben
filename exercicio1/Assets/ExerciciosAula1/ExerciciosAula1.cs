using UnityEngine;

/// <summary>
/// Monta no mundo uma zona de demonstração separada do percurso principal:
/// o prefab vermelho reutilizado dez vezes e a bola elástica nas escadas.
/// Fica afastada da câmara do jogo, mas pode ser inspecionada na Scene.
/// </summary>
public static class ExerciciosAula1
{
    private const string NomeZona = "Demonstrações Moodle - Aula 1";

    public static void ConstruirDemonstracoes()
    {
        if (GameObject.Find(NomeZona) != null)
            return;

        GameObject prefab = Resources.Load<GameObject>("ExerciciosAula1/Cubo");
        if (prefab == null)
        {
            Debug.LogError("Não foi encontrado Resources/ExerciciosAula1/Cubo.prefab");
            return;
        }

        GameObject zona = new GameObject(NomeZona);
        zona.transform.position = new Vector3(30f, 0f, 0f);
        CriarExercicioPrefab(zona.transform, prefab);
        CriarExercicioFisica(zona.transform);
    }

    private static void CriarExercicioPrefab(Transform pai, GameObject prefab)
    {
        GameObject grupo = new GameObject("Exercício 1 - Cubo vermelho e prefab x10");
        grupo.transform.SetParent(pai, false);
        grupo.transform.localPosition = new Vector3(0f, 0f, 0f);
        CriarCubo(grupo.transform, "Plano das cópias", new Vector3(6.4f, -0.15f, 1.25f),
            new Vector3(18f, 0.3f, 6f), CriarMaterial("Material Plano dos Cubos", new Color(0.35f, 0.38f, 0.42f)));

        Material textura = Resources.Load<Material>("ExerciciosAula1/textura-xadrez");
        for (int i = 0; i < 10; i++)
        {
            GameObject cubo = InstanciarPrefab(prefab, grupo.transform);
            cubo.name = i == 0 ? "Cubo (Prefab Original)" : "Cubo (Cópia " + i + ")";
            float fator = 0.75f + (i % 4) * 0.2f;
            cubo.transform.localScale = new Vector3(2f * fator, 0.5f * fator, 1f * fator);
            if (i == 0)
                cubo.transform.localScale = new Vector3(2f, 0.5f, 1f);
            cubo.transform.localPosition = new Vector3((i % 5) * 3.2f, 0.25f * fator, (i / 5) * 2.5f);

            if (i >= 7 && textura != null)
            {
                Renderer render = cubo.GetComponent<Renderer>();
                if (render != null)
                    render.sharedMaterial = textura;
            }
        }
    }

    private static void CriarExercicioFisica(Transform pai)
    {
        GameObject grupo = new GameObject("Exercício 2 - Bola elástica, escadas e limites");
        grupo.transform.SetParent(pai, false);
        grupo.transform.localPosition = new Vector3(20f, 0f, 10f);

        Material verde = CriarMaterial("Material Plano - verde", new Color(0.24f, 0.62f, 0.34f));
        Material azul = CriarMaterial("Material Bola - azul", new Color(0.15f, 0.42f, 0.95f));
        Material laranja = CriarMaterial("Material Escadas - laranja", new Color(0.95f, 0.48f, 0.14f));
        PhysicsMaterial elastico = Resources.Load<PhysicsMaterial>("ExerciciosAula1/elastico");

        CriarCubo(grupo.transform, "Plano com limites", new Vector3(0f, -0.35f, 6f),
            new Vector3(8f, 0.7f, 20f), verde);

        // Sete degraus em descida dão à bola um percurso com ressaltos.
        for (int i = 0; i < 7; i++)
        {
            float altura = 3.8f - i * 0.48f;
            CriarCubo(grupo.transform, "Degrau " + (i + 1), new Vector3(0f, altura, 2.5f + i * 1.8f),
                new Vector3(4.4f, 0.45f, 2f), i % 2 == 0 ? laranja : verde);
        }

        // Guardas laterais e parede final impedem que a bola saia do plano.
        CriarCubo(grupo.transform, "Limite esquerdo", new Vector3(-3.85f, 0.65f, 6f),
            new Vector3(0.3f, 2f, 20f), laranja);
        CriarCubo(grupo.transform, "Limite direito", new Vector3(3.85f, 0.65f, 6f),
            new Vector3(0.3f, 2f, 20f), laranja);
        CriarCubo(grupo.transform, "Limite final", new Vector3(0f, 0.65f, 15.8f),
            new Vector3(8f, 2f, 0.3f), laranja);

        GameObject bola = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bola.name = "Bola elástica - Rigidbody";
        bola.transform.SetParent(grupo.transform, false);
        bola.transform.localPosition = new Vector3(0f, 6.3f, 1f);
        bola.transform.localScale = Vector3.one * 1.2f;
        bola.GetComponent<Renderer>().sharedMaterial = azul;
        SphereCollider collider = bola.GetComponent<SphereCollider>();
        collider.material = elastico;
        Rigidbody rb = bola.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.useGravity = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        CriarBolaDeslizante(pai);
        CriarExercicioColisao(pai);
    }

    private static void CriarBolaDeslizante(Transform pai)
    {
        GameObject grupo = new GameObject("Aula 2 - Bola a deslizar continuamente com AddForce");
        grupo.transform.SetParent(pai, false);
        grupo.transform.localPosition = new Vector3(45f, 0f, -12f);

        Material azul = CriarMaterial("Material Bola Deslizante", new Color(0.18f, 0.55f, 0.9f));
        Material cinzento = CriarMaterial("Material Plano Liso", new Color(0.55f, 0.6f, 0.65f));
        CriarCubo(grupo.transform, "Plano de deslize", new Vector3(0f, -0.35f, 6f),
            new Vector3(5f, 0.7f, 20f), cinzento);
        CriarCubo(grupo.transform, "Parede esquerda do plano", new Vector3(-2.35f, 0.5f, 6f),
            new Vector3(0.3f, 1.7f, 20f), cinzento);
        CriarCubo(grupo.transform, "Parede direita do plano", new Vector3(2.35f, 0.5f, 6f),
            new Vector3(0.3f, 1.7f, 20f), cinzento);
        CriarCubo(grupo.transform, "Parede final do plano", new Vector3(0f, 0.5f, 15.8f),
            new Vector3(5f, 1.7f, 0.3f), cinzento);

        GameObject bola = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bola.name = "Bola - AddForce contínuo";
        bola.transform.SetParent(grupo.transform, false);
        bola.transform.localPosition = new Vector3(0f, 0.7f, 0f);
        bola.GetComponent<Renderer>().sharedMaterial = azul;
        SphereCollider col = bola.GetComponent<SphereCollider>();
        col.material = Resources.Load<PhysicsMaterial>("gelo");
        Rigidbody rb = bola.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.useGravity = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        bola.AddComponent<bolaDeslizante>().bola = rb;
    }

    private static void CriarExercicioColisao(Transform pai)
    {
        GameObject grupo = new GameObject("Aula 3 - Crescer ao colidir com tag bad");
        grupo.transform.SetParent(pai, false);
        grupo.transform.localPosition = new Vector3(45f, 0f, 13f);
        Material cinzento = CriarMaterial("Material Plano de Colisão", new Color(0.42f, 0.45f, 0.5f));
        CriarCubo(grupo.transform, "Plano da colisão", new Vector3(0f, -0.15f, 3f),
            new Vector3(5f, 0.3f, 10f), cinzento);

        GameObject prefab = Resources.Load<GameObject>("ExerciciosAula1/Cubo");
        GameObject cubo = InstanciarPrefab(prefab, grupo.transform);
        cubo.name = "Cubo que aumenta ao colidir";
        cubo.transform.localScale = new Vector3(1f, 0.5f, 1f);
        cubo.transform.localPosition = new Vector3(0f, 0.25f, 0f);
        Rigidbody corpo = cubo.AddComponent<Rigidbody>();
        corpo.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        corpo.AddForce(Vector3.forward * 2f, ForceMode.VelocityChange);
        cubo.AddComponent<CrescerAoColidir>();

        GameObject obstaculo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obstaculo.name = "Obstáculo bad";
        obstaculo.tag = "bad";
        obstaculo.transform.SetParent(grupo.transform, false);
        obstaculo.transform.localPosition = new Vector3(0f, 0.6f, 4f);
        obstaculo.transform.localScale = new Vector3(3f, 1.2f, 0.5f);
        obstaculo.GetComponent<Renderer>().sharedMaterial = CriarMaterial("Material Obstáculo", new Color(0.2f, 0.2f, 0.24f));
    }

    private static void CriarCubo(Transform pai, string nome, Vector3 posicao, Vector3 escala, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = nome;
        obj.transform.SetParent(pai, false);
        obj.transform.localPosition = posicao;
        obj.transform.localScale = escala;
        obj.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static GameObject InstanciarPrefab(GameObject prefab, Transform pai)
    {
#if UNITY_EDITOR
        GameObject instancia = UnityEditor.PrefabUtility.InstantiatePrefab(prefab, pai) as GameObject;
        if (instancia != null)
            return instancia;
#endif
        return Object.Instantiate(prefab, pai);
    }

    private static Material CriarMaterial(string nome, Color cor)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.name = nome;
        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", cor);
        else if (material.HasProperty("_Color"))
            material.color = cor;
        return material;
    }
}
