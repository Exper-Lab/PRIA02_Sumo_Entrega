using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(NetworkObject), typeof(Rigidbody))]
public class MovementPlayer : NetworkBehaviour
{
    public float moveForce = 5f;
    public float maxSpeed = 8f;
    private Rigidbody body;
    private Renderer visual;
    private MaterialPropertyBlock block;
    private Vector3 serverInput;
    private double lastInput;
    private double lastColor = -1;
    private Color previousColor = Color.clear;
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private static readonly int LegacyColor = Shader.PropertyToID("_Color");

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        visual = GetComponentInChildren<Renderer>();
        block = new MaterialPropertyBlock();
    }

    public override void OnNetworkSpawn()
    {
        body.isKinematic = !IsServer;
        if (IsServer)
        {
            // Posiciones separadas en una cuadrícula para los primeros jugadores.
            int slot = (int)(OwnerClientId % 16);
            body.position = new Vector3(-3f + (slot % 4) * 2f, 1f, -3f + (slot / 4) * 2f);
            body.linearVelocity = Vector3.zero;
        }
    }

    private static Vector3 ReadMovement()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !Application.isFocused) return Vector3.zero;
        float x = 0f;
        float z = 0f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x--;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x++;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) z--;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) z++;
        return new Vector3(x, 0f, z);
    }

    void FixedUpdate()
    {
        if (!IsSpawned) return;
        if (IsOwner)
        {
            Vector3 input = ReadMovement();
            MoveRequestRpc(Vector3.ClampMagnitude(input, 1f));
        }
        if (!IsServer) return;
        if (Time.unscaledTimeAsDouble - lastInput > 0.25) serverInput = Vector3.zero;
        body.AddForce(serverInput * moveForce, ForceMode.Force);
        Vector3 velocity = body.linearVelocity;
        Vector3 horizontal = Vector3.ClampMagnitude(new Vector3(velocity.x, 0, velocity.z), maxSpeed);
        body.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
        // Respawn de prueba; mejora propuesta, no requisito del botón Color.
        if (body.position.y < -8f)
        {
            body.position = new Vector3((OwnerClientId % 4) * 2f - 3f, 1f, 0);
            body.linearVelocity = Vector3.zero;
        }
        SyncPositionRpc(body.position);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void MoveRequestRpc(Vector3 input, RpcParams rpc = default)
    {
        if (rpc.Receive.SenderClientId != OwnerClientId) return;
        if (!float.IsFinite(input.x) || !float.IsFinite(input.z)) return;
        serverInput = Vector3.ClampMagnitude(new Vector3(input.x, 0, input.z), 1f);
        lastInput = Time.unscaledTimeAsDouble;
    }

    [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
    private void SyncPositionRpc(Vector3 position)
    {
        if (!IsServer) body.position = position;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    public void ChangeColorRandomRpc(RpcParams rpc = default)
    {
        if (rpc.Receive.SenderClientId != OwnerClientId) return;
        if (Time.unscaledTimeAsDouble - lastColor < 0.15) return;
        lastColor = Time.unscaledTimeAsDouble;
        Color next = Random.ColorHSV(0f, 1f, 0.65f, 1f, 0.65f, 1f);
        if (Vector3.Distance(new Vector3(next.r, next.g, next.b),
            new Vector3(previousColor.r, previousColor.g, previousColor.b)) < 0.2f)
            next = new Color(1f - previousColor.r, 1f - previousColor.g, 1f - previousColor.b);
        previousColor = next;
        ApplyColorRpc(next);
    }

    [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
    private void ApplyColorRpc(Color value) => ApplyColor(value);

    // Incluye el color actual al crear la réplica para un cliente que entra más tarde.
    protected override void OnSynchronize<T>(ref BufferSerializer<T> serializer)
    {
        serializer.SerializeValue(ref previousColor);
        if (serializer.IsReader && previousColor.a > 0f) ApplyColor(previousColor);
    }

    private void ApplyColor(Color value)
    {
        if (visual == null) return;
        visual.GetPropertyBlock(block);
        block.SetColor(BaseColor, value);
        block.SetColor(LegacyColor, value);
        visual.SetPropertyBlock(block);
        Debug.Log($"PRIA02 | Observador {NetworkManager.LocalClientId} | Jugador {OwnerClientId} | RGB {ColorUtility.ToHtmlStringRGB(value)}");
    }
}
