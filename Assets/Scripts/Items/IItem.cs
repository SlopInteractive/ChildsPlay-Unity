using PurrNet;
using PurrNet.Prediction;
using UnityEngine;


public interface IItem
{
    // IMPORTANT: All of those methods **need** to be called on simulation tick.
    void OnPickup(PlayerID playerID);
    void UseItem(PlayerID playerID);
}