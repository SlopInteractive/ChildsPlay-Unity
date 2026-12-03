using PurrNet.StateMachine;

public class OrchestratorRoundState : StateNode
{
    public void EndRound()
    {
        if (!networkManager.isServer) return;
        machine.Next();
    }
}