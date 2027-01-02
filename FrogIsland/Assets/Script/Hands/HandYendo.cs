using UnityEngine;

public class HandYendo : IHandState
{
    private readonly Hand hand;

    public HandYendo(Hand hand)
    {
        this.hand = hand;
    }

    public void Enter() { }

    public void Update()
    {
        Vector3 posAnterior = hand.transform.position;
        Vector3 destino = hand.Config.Target.position;

        hand.MoverHacia(destino, hand.RotInicial * Quaternion.Euler(180f, 0f, 0f));

        // Revisa todo el tramo recorrido en este frame
        Collider[] tocados = Physics.OverlapCapsule(posAnterior, hand.transform.position,
            hand.Config.RadioAgarre, hand.Config.Agarrables, QueryTriggerInteraction.Collide);

        if (tocados.Length > 0)
        {
            hand.Tocado = tocados[0];
            hand.CambiarEstado(HandStates.Agarrar);
        }
        else if (hand.transform.position == destino)
        {
            hand.CambiarEstado(HandStates.Volviendo);
        }
    }

    public void LateUpdate() { }
    public void Exit() { }
}
