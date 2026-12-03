using PurrNet.StateMachine;

public class OrchestratorCleanupRoundState : StateNode
{
    public override void Enter(bool asServer)
    {
        if (!networkManager.isServer) return;
        // networkManager.sceneModule.UnloadSceneAsync("TestNetworkingScene");
        machine.Next();
    }
}