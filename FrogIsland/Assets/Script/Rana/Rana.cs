using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Rana : MonoBehaviour
{
    [SerializeField] private RanaStates estadoActual;

    private Dictionary<RanaStates, IRanaState> estados;
    public Rigidbody Rb { get; private set; }
    public Quaternion RotInicial { get; private set; }

    public GameObject RanaCuerpo;

    private Vector3 inicioLocal;
    public Vector3 PosInicial => transform.parent.TransformPoint(inicioLocal);
    public Vector3 InicioLocal => inicioLocal;

    [Header("Bobbing")]
    [SerializeField] private float alturaBobbing = 0.05f;
    [SerializeField] private float duracionBobbing = 4f;

    void Awake()
    {
        Rb = GetComponent<Rigidbody>();
        Rb.freezeRotation = true;

        estados = new Dictionary<RanaStates, IRanaState>
        {
            { RanaStates.Quieto, new RanaQuieta(this) }
        };
    }
    void Start()
    {
        estadoActual = RanaStates.Quieto;
        estados[estadoActual].Enter();
    }

    void Update()
    {
        estados[estadoActual].Update();
    }

    void FixedUpdate()
    {
        estados[estadoActual].FixedUpdate();
    }

    public void CambiarEstado(RanaStates nuevoEstado)
    {
        if (nuevoEstado == estadoActual) return;

        estados[estadoActual].Exit();
        estadoActual = nuevoEstado;
        estados[estadoActual].Enter();
    }
    public void Bobbing(float tiempo)
    {
        float t = (1f - Mathf.Cos(tiempo * 2f * Mathf.PI / duracionBobbing)) / 2f;

        RanaCuerpo.transform.localPosition = Vector3.Lerp(
            inicioLocal,
            inicioLocal + Vector3.up * alturaBobbing,
            t);
    }
}
