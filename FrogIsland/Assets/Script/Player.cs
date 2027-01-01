using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

    [RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{

    [SerializeField] private float velocidad = 5f;
    [SerializeField] private PlayerStates estadoActual; // visible en el Inspector para testear

    private Dictionary<PlayerStates, IPlayerState> estados;

    // Variables que usan los estados
    public Rigidbody Rb { get; private set; }
    public Vector2 Entrada { get; private set; }
    public float Velocidad => velocidad;

    // Condiciones para cambiar de estado
    public bool QuiereMoverse => Entrada != Vector2.zero;

    void Awake()
    {
        Rb = GetComponent<Rigidbody>();
        Rb.freezeRotation = true; // para que no se caiga al chocar

        estados = new Dictionary<PlayerStates, IPlayerState>
        {
            { PlayerStates.Quieto, new PlayerQuieto(this) },
            { PlayerStates.Movimiento, new PlayerMovement(this) }
        };
    }

    void Start()
    {
        estadoActual = PlayerStates.Quieto;
        estados[estadoActual].Enter();
    }

    void Update()
    {
        Entrada = LeerEntrada();
        estados[estadoActual].Update();
    }

    void FixedUpdate()
    {
        estados[estadoActual].FixedUpdate();
    }

    public void CambiarEstado(PlayerStates nuevoEstado)
    {
        if (nuevoEstado == estadoActual) return;

        estados[estadoActual].Exit();
        estadoActual = nuevoEstado;
        estados[estadoActual].Enter();
    }

    private Vector2 LeerEntrada()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return Vector2.zero;

        Vector2 entrada = Vector2.zero;
        if (teclado.wKey.isPressed) entrada.y += 1f;
        if (teclado.sKey.isPressed) entrada.y -= 1f;
        if (teclado.dKey.isPressed) entrada.x += 1f;
        if (teclado.aKey.isPressed) entrada.x -= 1f;

        return entrada.normalized; // en diagonal no va más rápido
    }
}
