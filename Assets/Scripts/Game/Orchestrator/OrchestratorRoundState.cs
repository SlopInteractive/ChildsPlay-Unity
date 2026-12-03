using PurrNet.StateMachine;

public class OrchestratorRoundState : StateNode
{
    public void EndRound()
    {
        machine.Next();
    }
}