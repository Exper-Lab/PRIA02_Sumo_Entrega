using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ConfigurarSumo
{
    const string Escena = "Assets/Scenes/Dohyo.unity";
    const string Prefab = "Assets/Prefabs/Sumotori.prefab";

    [MenuItem("PRIA02/Preparar partida")]
    public static void Preparar()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != Escena)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            scene = EditorSceneManager.OpenScene(Escena);
        }
        if (Object.FindAnyObjectByType<UIManager>() != null) return;

        var player = PrefabUtility.LoadPrefabContents(Prefab);
        try
        {
            if (!player.GetComponent<NetworkObject>()) player.AddComponent<NetworkObject>();
            if (!player.GetComponent<MovementPlayer>()) player.AddComponent<MovementPlayer>();
            PrefabUtility.SaveAsPrefabAsset(player, Prefab);
        }
        finally { PrefabUtility.UnloadPrefabContents(player); }

        // Guarda el identificador de red que Netcode asigna al importar el prefab.
        AssetDatabase.ImportAsset(Prefab, ImportAssetOptions.ForceSynchronousImport);
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
        PrefabUtility.SavePrefabAsset(playerPrefab);

        var network = new GameObject("NetworkManager");
        var transport = network.AddComponent<UnityTransport>();
        transport.SetConnectionData("127.0.0.1",7777,"127.0.0.1");
        var manager = network.AddComponent<NetworkManager>();
        manager.NetworkConfig ??= new NetworkConfig();
        manager.NetworkConfig.NetworkTransport = transport;
        manager.NetworkConfig.PlayerPrefab = playerPrefab;

        var canvasObject = new GameObject("Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960,540);
        scaler.matchWidthOrHeight = 0.5f;
        var ui = canvasObject.AddComponent<UIManager>();
        var bar = Panel(canvasObject.transform,"Panel de partida",new Vector2(14,-14),new Vector2(365,104));
        ui.hostButton = Boton(bar,"Host",0);
        ui.clientButton = Boton(bar,"Client",116);
        ui.colorButton = Boton(bar,"Color",232);
        ui.statusText = Etiqueta(bar,"Estado","Elige Host o Client",new Vector2(8,-49),new Vector2(345,24));
        ui.playersText = Etiqueta(bar,"Jugadores","",new Vector2(8,-75),new Vector2(345,22));
        new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(Escena,true)};
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("PRIA02 - Escena multijugador guardada");
    }

    static RectTransform Rect(Transform padre,string nombre,Vector2 posicion,Vector2 size)
    {
        var r = (RectTransform)new GameObject(nombre,typeof(RectTransform)).transform;
        r.SetParent(padre,false);
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0,1);
        r.anchoredPosition = posicion;
        r.sizeDelta = size;
        return r;
    }

    static RectTransform Panel(Transform padre,string nombre,Vector2 posicion,Vector2 size)
    {
        var r = Rect(padre,nombre,posicion,size);
        r.gameObject.AddComponent<Image>().color = new Color(.07f,.10f,.16f,.92f);
        return r;
    }

    static Text Etiqueta(Transform padre,string nombre,string valor,Vector2 posicion,Vector2 size)
    {
        var text = Rect(padre,nombre,posicion,size).gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 17;
        text.alignment = TextAnchor.MiddleLeft;
        text.color = Color.white;
        text.text = valor;
        text.raycastTarget = false;
        return text;
    }

    static Button Boton(Transform padre,string nombre,int x)
    {
        var r = Panel(padre,nombre,new Vector2(8+x,-7),new Vector2(108,38));
        var b = r.gameObject.AddComponent<Button>();
        b.targetGraphic = r.GetComponent<Image>();
        b.targetGraphic.color = new Color(.19f,.34f,.48f);
        Etiqueta(r,"Texto",nombre,Vector2.zero,r.sizeDelta).alignment = TextAnchor.MiddleCenter;
        return b;
    }
}
