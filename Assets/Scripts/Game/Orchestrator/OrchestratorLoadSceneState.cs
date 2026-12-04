using PurrNet.StateMachine;

public class OrchestratorLoadSceneState : StateNode
{
    public string SceneToLoad = "TestNetworkingScene";
    
    public override void Enter()
    {
        if (!networkManager.isServer) return;
        networkManager.sceneModule.LoadSceneAsync(SceneToLoad);

        machine.Next();
    }
}