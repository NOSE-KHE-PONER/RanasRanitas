public enum HandStates
{
    Quieta,
    Yendo,
    Volviendo,
    Agarrar
}

public interface IHandState
{
    void Enter();
    void Update();
    void LateUpdate();
    void Exit();
}
