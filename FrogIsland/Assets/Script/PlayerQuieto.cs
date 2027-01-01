using UnityEngine;

public class PlayerQuieto : IPlayerState
{
    private readonly Player player;

    public PlayerQuieto(Player player)
    {
        this.player = player;
    }

    public void Enter()
    {
        Frenar();
    }

    public void Update()
    {
        if (player.QuiereMoverse)
            player.CambiarEstado(PlayerStates.Movimiento);
    }

    public void FixedUpdate()
    {
        Frenar();
    }

    public void Exit() { }

    // Cero en X y Z; se conserva Y para que la gravedad siga funcionando
    private void Frenar()
    {
        player.Rb.linearVelocity = new Vector3(0f, player.Rb.linearVelocity.y, 0f);
    }
}
