using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

public class TestItem : PredictedIdentity<TestItem.State>, IItem
{
    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }

    public void OnPickup(PlayerID playerID)
    {
        throw new System.NotImplementedException();
    }

    public void UseItem(PlayerID playerID)
    {
        throw new System.NotImplementedException();
    }
}
