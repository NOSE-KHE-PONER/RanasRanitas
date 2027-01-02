
public enum PlayerStates
{
    Quieto,
    Movimiento
}

public interface IPlayerState
{
    void Enter();
    void Update();
    void FixedUpdate();
    void Exit();
}
