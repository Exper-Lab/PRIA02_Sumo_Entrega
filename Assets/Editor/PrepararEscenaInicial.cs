using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class PrepararEscenaInicial
{
    private const string Escena = "Assets/Scenes/Dohyo.unity";
    private const string Prefab = "Assets/Prefabs/Sumotori.prefab";

    static PrepararEscenaInicial()
    {
        EditorApplication.delayCall += Preparar;
    }

    private static void Preparar()
    {
        if (System.IO.File.Exists(Escena) || EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        var original = SceneManager.GetActiveScene();
        if (original.path != "Assets/Scenes/SampleScene.unity" || original.isDirty)
            return;

        if (!EditorSceneManager.SaveScene(original, Escena, true))
            return;

        var escena = EditorSceneManager.OpenScene(Escena);
        var terreno = GameObject.CreatePrimitive(PrimitiveType.Plane);
        terreno.name = "Dohyo";

        var camara = Camera.main;
        if (camara != null)
        {
            camara.transform.position = new Vector3(0f, 2.8f, -10f);
            camara.transform.LookAt(Vector3.zero);
        }

        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        var luchador = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        luchador.name = "Sumotori";
        luchador.transform.position = Vector3.up;
        luchador.transform.localScale = new Vector3(1f, 0.5f, 1f);
        var cuerpo = luchador.AddComponent<Rigidbody>();
        cuerpo.mass = 0.35f;
        cuerpo.linearDamping = 0.5f;
        cuerpo.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        PrefabUtility.SaveAsPrefabAsset(luchador, Prefab);
        Object.DestroyImmediate(luchador);

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);
        Selection.activeGameObject = terreno;
        Debug.Log("PRIA02: escena Dohyo y prefab Sumotori preparados.");
    }
}
