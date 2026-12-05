using UnityEngine;

public class BoomSound : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var manager = gameObject.AddComponent<AudioManager>();
        manager.PlaySound(AudioManager.Sounds.BOOM);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
