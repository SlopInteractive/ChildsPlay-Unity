using PurrNet.StateMachine;

public class OrchestratorLoadSceneState : StateNode
{
    public override void Enter()
    {
        networkManager.sceneModule.LoadSceneAsync("TestNetworkingScene");

        machine.Next();
    }
}