using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;


public class UIManager : MonoBehaviour
{
    public Button hostButton;
    public Button clientButton;
    public Button colorButton;
    public Text statusText;
    public Text playersText;

    void Start()
    {
        Application.runInBackground = true;
        hostButton.onClick.AddListener(StartHost);
        clientButton.onClick.AddListener(StartClient);
        colorButton.onClick.AddListener(ChangeColor);
    }

    void OnDestroy()
    {
        if (hostButton != null) hostButton.onClick.RemoveListener(StartHost);
        if (clientButton != null) clientButton.onClick.RemoveListener(StartClient);
        if (colorButton != null) colorButton.onClick.RemoveListener(ChangeColor);
    }

    void StartHost()
    {
        var net = NetworkManager.Singleton;
        if (net == null || net.IsListening) return;
        statusText.text = net.StartHost() ? "Iniciando HOST" : "No se pudo iniciar HOST";
    }

    void StartClient()
    {
        var net = NetworkManager.Singleton;
        if (net == null || net.IsListening) return;
        statusText.text = net.StartClient() ? "Conectando cliente..." : "No se pudo iniciar CLIENTE";
    }

    void Update()
    {
        var net = NetworkManager.Singleton;
        bool listening = net != null && net.IsListening;
        hostButton.interactable = !listening;
        clientButton.interactable = !listening;
        colorButton.interactable = LocalPlayer() != null;
        if (!listening) return;
        statusText.text = net.IsHost ? "Modo HOST" : net.IsConnectedClient ? "Modo CLIENTE" : "Conectando...";
        int total = 0;
        foreach (NetworkObject obj in net.SpawnManager.SpawnedObjectsList)
            if (obj.IsPlayerObject) total++;
        playersText.text = $"Jugadores: {total}     ·     WASD o flechas";

    }

    MovementPlayer LocalPlayer()
    {
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsClient || !net.IsConnectedClient || net.LocalClient == null) return null;
        var obj = net.LocalClient.PlayerObject;
        return obj != null ? obj.GetComponent<MovementPlayer>() : null;
    }

    void ChangeColor()
    {
        var own = LocalPlayer();
        if (own != null && own.IsOwner) own.ChangeColorRandomRpc();
    }
}
