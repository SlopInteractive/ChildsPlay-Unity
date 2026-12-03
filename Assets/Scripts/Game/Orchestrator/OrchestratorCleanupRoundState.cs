using PurrNet.StateMachine;

public class OrchestratorCleanupRoundState : StateNode
{
    public override void Enter(bool asServer)
    {
        // networkManager.sceneModule.UnloadSceneAsync("TestNetworkingScene");
        machine.Next();
    }
}