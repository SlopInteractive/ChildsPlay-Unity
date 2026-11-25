using PurrNet.Prediction;

public class PredictedParent : PredictedIdentity<PredictedParent.PredictedParentData>
{
    public struct PredictedParentData : IPredictedData<PredictedParentData>
    {
        public PredictedComponentID? parent;

        public void Dispose() { }
    }

    
    protected override void GetUnityState(ref PredictedParentData state)
    {
        var parent = transform.parent;
        if (parent)
        {
            var pid = parent.GetComponentInParent<PredictedIdentity>();
            state.parent = pid ? pid.id : null;
        }
        else
        {
            state.parent = null;
        }
    }

    protected override void SetUnityState(PredictedParentData state)
    {
        if (!state.parent.HasValue)
        {
            transform.SetParent(null);
            return;
        }

        PredictedParentData current = default;
        GetUnityState(ref current);

        if (!current.parent.HasValue || !state.parent.Value.Equals(current.parent.Value))
        {
            transform.SetParent(state.parent.Value.TryGetGameObject(predictionManager, out var parent)
                ? parent.transform
                : null);
        }
    }
}