using UnityEngine;

[CreateAssetMenu(fileName = "ItemPoolEntry", menuName = "Scriptable Objects/ItemPoolEntry")]
public class ItemPoolEntry : ScriptableObject
{
    public GameObject ItemPrefab;
    public int ChanceWeight = 1;
}
