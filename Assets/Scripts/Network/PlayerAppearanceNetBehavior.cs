using PurrNet;
using UnityEngine;

public class PlayerAppearanceNetBehavior : NetworkBehaviour
{
    [SerializeField] private PlayerSpriteManager _playerSprite;

    public void SetAppearanceFromServer(int hair, int eyes, int shirt, int shoes)
    {
        if (!isServer)
        {
            Debug.LogWarning("Only the server can set a player's appearance.", this);
            return;
        }

        SetAppearanceObserversRpc(hair, eyes, shirt, shoes);
    }

    [ObserversRpc(runLocally: true, bufferLast: true)]
    private void SetAppearanceObserversRpc(int hair, int eyes, int shirt, int shoes)
    {
        _playerSprite.SetClothingSelection(hair, eyes, shirt, shoes);
    }
}
