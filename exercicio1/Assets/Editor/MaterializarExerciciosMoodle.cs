#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Materializa as demonstrações da Aula 1 e Física dentro das cenas do jogo,
/// para que fiquem guardadas no projeto e editáveis na Hierarchy.
/// </summary>
public static class MaterializarExerciciosMoodle
{
    private static readonly string[] Cenas =
    {
        "Assets/Scenes/Nivel1.unity",
        "Assets/Scenes/Nivel2.unity"
    };

    [MenuItem("Exercicio 1/Preparar exercícios Moodle nas cenas")]
    public static void PrepararExerciciosNasCenas()
    {
        ConfigurarIdentidadeDoJogo();

        foreach (string caminho in Cenas)
        {
            Scene cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
            GameObject anterior = GameObject.Find("Demonstrações Moodle - Aula 1");
            if (anterior != null)
                Object.DestroyImmediate(anterior);

            ExerciciosAula1.ConstruirDemonstracoes();
            EditorSceneManager.MarkSceneDirty(cena);

            EditorSceneManager.SaveScene(cena);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Demonstrações do Moodle guardadas nas cenas Nivel1 e Nivel2.");
    }

    private static void ConfigurarIdentidadeDoJogo()
    {
        PlayerSettings.productName = "Exercicio 1";
        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Branding/Exercicio1-Icon.png");
        if (icon == null)
        {
            Debug.LogWarning("Não foi encontrado o ícone em Assets/Branding/Exercicio1-Icon.png.");
            return;
        }

        int[] tamanhos = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Application);
        Texture2D[] icones = new Texture2D[tamanhos.Length];
        for (int i = 0; i < icones.Length; i++)
            icones[i] = icon;

        PlayerSettings.SetIcons(NamedBuildTarget.Standalone, icones, IconKind.Application);
    }
}
#endif
