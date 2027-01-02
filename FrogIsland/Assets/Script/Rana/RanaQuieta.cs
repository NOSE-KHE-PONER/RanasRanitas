using UnityEngine;

public class RanaQuieta : IRanaState
{
    private readonly Rana rana;
    private float tiempo;

    public RanaQuieta(Rana rana)
    {
        this.rana = rana;
    }
    public void Enter() => tiempo = 0f;
    
    public void Update()
    {
        //if (rana.QuiereMoverse)
        //    rana.CambiarEstado(RanaState.Movimiento);
        tiempo += Time.deltaTime;
        rana.Bobbing(tiempo);
    }
    public void Exit() {}

    public void FixedUpdate() {}
}
