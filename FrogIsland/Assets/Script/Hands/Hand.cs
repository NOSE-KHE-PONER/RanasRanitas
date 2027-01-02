using System.Collections.Generic;
using UnityEngine;

public class Hand : MonoBehaviour
{
    [SerializeField] private HandStates estadoActual; // visible para testear

    private Dictionary<HandStates, IHandState> estados;
    private Vector3 inicioLocal;

    public Hands Config { get; private set; }
    public Quaternion RotInicial { get; private set; }
    public Vector3 PosInicial => transform.parent.TransformPoint(inicioLocal);
    public Vector3 InicioLocal => inicioLocal;
    public Collider Tocado { get; set; } // lo que se acaba de tocar

    [Header("Bobbing")]
    [SerializeField] private float alturaBobbing = 0.05f;
    [SerializeField] private float duracionBobbing = 4f;
    public void Inicializar(Hands config)
    {
        Config = config;
        inicioLocal = transform.localPosition;
        RotInicial = transform.localRotation;

        estados = new Dictionary<HandStates, IHandState>
        {
            { HandStates.Quieta, new HandQuieta(this) },
            { HandStates.Yendo, new HandYendo(this) },
            { HandStates.Volviendo, new HandVolviendo(this) },
            { HandStates.Agarrar, new HandAgarrar(this) }
        };

        estadoActual = HandStates.Quieta;
        estados[estadoActual].Enter();
    }

    void Update() => estados[estadoActual].Update();

    void LateUpdate() => estados[estadoActual].LateUpdate();

    #region CambiosDeEstados
    public void Lanzar()
    {
        if (estadoActual == HandStates.Quieta)
            CambiarEstado(HandStates.Yendo);
    }

    public void Soltar()
    {
        if (estadoActual == HandStates.Agarrar)
            CambiarEstado(HandStates.Volviendo);
    }

    public void CambiarEstado(HandStates nuevoEstado)
    {
        if (nuevoEstado == estadoActual) return;

        estados[estadoActual].Exit();
        estadoActual = nuevoEstado;
        estados[estadoActual].Enter();
    }
#endregion

    public void MoverHacia(Vector3 destino, Quaternion rotDestino)
    {
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation, rotDestino, Config.VelocidadRotacion * Time.deltaTime);

        transform.position = Vector3.MoveTowards(
            transform.position, destino, Config.Velocidad * Time.deltaTime);
    }
    public void Bobbing(float tiempo)
    {
        float t = (1f - Mathf.Cos(tiempo * 2f * Mathf.PI / duracionBobbing)) / 2f;

        transform.localPosition = Vector3.Lerp(
            inicioLocal,
            inicioLocal + Vector3.up * alturaBobbing,
            t);
    }
}
