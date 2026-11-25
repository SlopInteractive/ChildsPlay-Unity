using System;
using PurrNet.Prediction;
using UnityEngine;

public class PickupableItem : PredictedIdentity<PickupableItem.State>
{
    private IItem _itemComponent;
    
    protected override void LateAwake()
    {
        _itemComponent = GetComponent<IItem>();
        if (_itemComponent == null)
        {
            throw new Exception("Item prefab does not have an IItem component.");
        }
        
        Debug.Log("Item: " + _itemComponent.GetType().Name + " has been initialized.");
    }

    public struct State : IPredictedData<State>
    {
        public void Dispose()
        {
        }
    }
}