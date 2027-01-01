
public enum PlayerStates
{
    Quieto,
    Movimiento
}

// Lo que todo estado tiene que implementar
public interface IPlayerState
{
    void Enter();
    void Update();
    void FixedUpdate();
    void Exit();
}
