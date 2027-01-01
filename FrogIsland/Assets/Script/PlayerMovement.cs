using UnityEngine;

public class PlayerMovement : IPlayerState
{
    private readonly Player player;

    public PlayerMovement(Player player)
    {
        this.player = player;
    }

    public void Enter() { }

    public void Update()
    {
        if (!player.QuiereMoverse)
            player.CambiarEstado(PlayerStates.Quieto);
    }

    public void FixedUpdate()
    {
        // Dirección relativa a hacia dónde mira el player
        Vector3 direccion = player.transform.right * player.Entrada.x
                          + player.transform.forward * player.Entrada.y;

        Vector3 movimiento = direccion * player.Velocidad;
        movimiento.y = player.Rb.linearVelocity.y;

        player.Rb.linearVelocity = movimiento;
    }

    public void Exit() { }
}
