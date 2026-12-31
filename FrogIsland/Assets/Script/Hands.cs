using UnityEngine;
using UnityEngine.InputSystem;

public class Hands : MonoBehaviour
{
    public GameObject _yellowHand;
    public GameObject _redHand;
    [SerializeField] private GameObject _Target;
    [SerializeField] private float velocidad;

    private enum Estado { Quieta, Yendo, Volviendo }

    private Estado estadoAmarilla;
    private Estado estadoRoja;
    private Vector3 inicioAmarilla;
    private Vector3 inicioRoja;

    void Start()
    {
        inicioAmarilla = _yellowHand.transform.localPosition;
        inicioRoja = _redHand.transform.localPosition;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && estadoAmarilla == Estado.Quieta)
            estadoAmarilla = Estado.Yendo;

        if (Mouse.current.rightButton.wasPressedThisFrame && estadoRoja == Estado.Quieta)
            estadoRoja = Estado.Yendo;

        Mover(_yellowHand.transform, inicioAmarilla, ref estadoAmarilla);
        Mover(_redHand.transform, inicioRoja, ref estadoRoja);
    }

    private void Mover(Transform mano, Vector3 inicioLocal, ref Estado estado)
    {
        if (estado == Estado.Quieta) return;

        Vector3 destino = estado == Estado.Yendo
            ? _Target.transform.position
            : mano.parent.TransformPoint(inicioLocal);

        mano.position = Vector3.MoveTowards(mano.position, destino, velocidad * Time.deltaTime);

        if (mano.position == destino)
            estado = estado == Estado.Yendo ? Estado.Volviendo : Estado.Quieta;
    }
}
