using UnityEngine;

public class HandVolviendo : IHandState
{
    private readonly Hand hand;

    public HandVolviendo(Hand hand)
    {
        this.hand = hand;
    }

    public void Enter() { }

    public void Update()
    {
        hand.MoverHacia(hand.PosInicial, hand.RotInicial);

        if (hand.transform.position == hand.PosInicial)
            hand.CambiarEstado(HandStates.Quieta);
    }

    public void LateUpdate() { }

    public void Exit()
    {
        hand.transform.localRotation = hand.RotInicial;
    }
}
