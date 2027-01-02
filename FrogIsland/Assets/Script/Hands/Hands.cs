using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.XR;

public class Hands : MonoBehaviour
{
    public Hand _yellowHand;
    public Hand _redHand;

    [SerializeField] private GameObject _Target;
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private float velocidadRotacion = 360f;

    [Header("Agarre")]
    [SerializeField] private LayerMask agarrables;
    [SerializeField] private float radioAgarre = 0.3f;

    public Transform Target => _Target.transform;
    public float Velocidad => velocidad;
    public float VelocidadRotacion => velocidadRotacion;
    public LayerMask Agarrables => agarrables;
    public float RadioAgarre => radioAgarre;

    [Header("Soltar")]
    [SerializeField] private Transform camara;
    [SerializeField] private float fuerzaSoltar = 3f;

    public Vector3 VelocidadSoltar => camara.forward * fuerzaSoltar;

    #region Ignorar
    public void IgnorarPlayer(Collider[] delObjeto)
    {
        StartCoroutine(IgnorarUnMomento(delObjeto));
    }

    private IEnumerator IgnorarUnMomento(Collider[] delObjeto)
    {
        Collider[] delPlayer = GetComponentsInChildren<Collider>();
        Ignorar(delObjeto, delPlayer, true);
        yield return new WaitForSeconds(0.5f);
        Ignorar(delObjeto, delPlayer, false);
    }

    private void Ignorar(Collider[] a, Collider[] b, bool ignorar)
    {
        foreach (Collider x in a)
            foreach (Collider y in b)
                if (x != null && y != null && x.enabled && y.enabled &&
                    x.gameObject.activeInHierarchy && y.gameObject.activeInHierarchy)
                    Physics.IgnoreCollision(x, y, ignorar);
    }
    #endregion

    void Awake()
    {
        _yellowHand.Inicializar(this);
        _redHand.Inicializar(this);
    }

    void Update()
    {
        if (Mouse.current == null || Keyboard.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame) _yellowHand.Lanzar();
        if (Mouse.current.rightButton.wasPressedThisFrame) _redHand.Lanzar();

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            _yellowHand.Soltar();
            _redHand.Soltar();
        }
    }
}
