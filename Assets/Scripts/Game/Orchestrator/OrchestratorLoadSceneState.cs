using PurrNet.StateMachine;

public class OrchestratorLoadSceneState : StateNode
{
    public override void Enter()
    {
        if (!networkManager.isServer) return;
        networkManager.sceneModule.LoadSceneAsync("TestNetworkingScene");

        machine.Next();
    }
}