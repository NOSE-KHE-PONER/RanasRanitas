using UnityEngine;
using UnityEngine.Animations;

public class HandAgarrar : IHandState
{
    private readonly Hand hand;

    private Transform objeto;
    private Quaternion rotObjeto;
    private Collider[] colliders;
    private Rigidbody rb;
    private bool eraKinematic;
    private RigidbodyInterpolation interpolacion;
    private float tiempo = 0f;

    public HandAgarrar(Hand hand)
    {
        this.hand = hand;
    }

    public void Enter()
    {
        rb = hand.Tocado.attachedRigidbody;
        objeto = rb != null ? rb.transform : hand.Tocado.transform;
        rotObjeto = Quaternion.Euler(0, 180f, 180f);

        if (rb != null)
        {
            eraKinematic = rb.isKinematic;
            interpolacion = rb.interpolation;
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.None;
        }

        // Sin colliders mientras está en la mano, así no empuja al player
        colliders = objeto.GetComponentsInChildren<Collider>();
        foreach (Collider c in colliders) c.enabled = false;
    }

    public void Update()
    {
        hand.MoverHacia(hand.PosInicial, hand.RotInicial);

        hand.transform.localRotation = Quaternion.Euler(0, 0, 180f);
        tiempo += Time.deltaTime;
        hand.Bobbing(tiempo);
    }

    public void LateUpdate()
    {
        if (objeto == null) return;

        objeto.SetPositionAndRotation(
            hand.transform.position,
            hand.transform.rotation * rotObjeto);

    }

    public void Exit()
    {
        if (objeto != null)
        {
            foreach (Collider c in colliders) c.enabled = true;
            hand.Config.IgnorarPlayer(colliders);

            if (rb != null)
            {
                rb.isKinematic = eraKinematic;
                rb.interpolation = interpolacion;

                if (!rb.isKinematic)
                {
                    rb.linearVelocity = hand.Config.VelocidadSoltar;
                    rb.angularVelocity = Vector3.zero;
                }
            }
        }

        objeto = null;
        rb = null;
        hand.Tocado = null;
    }
}
