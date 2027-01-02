public enum RanaStates
{
    Quieto
}
public interface IRanaState
{
    void Enter();
    void Update();
    void FixedUpdate();
    void Exit();
}