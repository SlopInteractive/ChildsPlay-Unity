using PurrNet;
using UnityEngine;

public class PlayerAppearanceNetBehavior : NetworkBehaviour
{
    [SerializeField] private PlayerSpriteManager _playerSprite;

    public void SetAppearance(int hair, int eyes, int shirt, int shoes)
    {
        if (!isOwner)
        {
            Debug.LogWarning("Only the owning player can set this player's appearance.", this);
            return;
        }

        _playerSprite.SetClothingSelection(hair, eyes, shirt, shoes);
        SetAppearanceServerRpc(hair, eyes, shirt, shoes);
    }

    [ServerRpc]
    private void SetAppearanceServerRpc(int hair, int eyes, int shirt, int shoes)
    {
        SetAppearanceObserversRpc(hair, eyes, shirt, shoes);
    }

    [ObserversRpc(runLocally: true, bufferLast: true)]
    private void SetAppearanceObserversRpc(int hair, int eyes, int shirt, int shoes)
    {
        _playerSprite.SetClothingSelection(hair, eyes, shirt, shoes);
    }
}
