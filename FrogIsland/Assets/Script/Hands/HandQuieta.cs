using UnityEngine;

public class HandQuieta : IHandState
{
    private readonly Hand hand;
    private float tiempo;
    public HandQuieta(Hand hand)
    {
        this.hand = hand;
    }
    public void Enter() => tiempo = 0f;
    public void Update() 
    {
        tiempo += Time.deltaTime;
        hand.Bobbing(tiempo);
    }

    public void LateUpdate() { }
    public void Exit() { }
}
