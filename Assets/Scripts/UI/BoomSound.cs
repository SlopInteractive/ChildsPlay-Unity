using UnityEngine;

public class BoomSound : MonoBehaviour
{
    private void Start()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogError("Cannot play the boom sound because no AudioManager is active.", this);
            return;
        }

        AudioManager.Instance.PlaySound(AudioManager.Sounds.BOOM);
    }
}
